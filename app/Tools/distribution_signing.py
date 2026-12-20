"""Optional native signing of staged copies. Credentials stay in the OS credential store."""
import json
import os
from pathlib import Path
import plistlib
import re
import subprocess


def setting(name, pattern):
    value = os.environ.get(name, '')
    if not re.fullmatch(pattern, value):
        raise ValueError(f'Missing or invalid {name}')
    return value


def run(*args):
    subprocess.run(args, check=True)


def sign_mac(bundle):
    identity = setting('AEGEAN_DEVELOPER_ID', r'Developer ID Application: .+ \([A-Z0-9]{10}\)')
    setting('AEGEAN_NOTARY_PROFILE', r'[A-Za-z0-9_.-]+')
    entitlements = Path(os.environ['AEGEAN_ENTITLEMENTS']).resolve()
    values = plistlib.loads(entitlements.read_bytes())
    if values.get('com.apple.security.get-task-allow'):
        raise ValueError('Debugging entitlement forbidden for distribution')
    for library in sorted((bundle / 'Contents/Frameworks').glob('*.dylib')):
        run('codesign', '--force', '--timestamp', '--options', 'runtime', '--sign', identity, library)
    run('codesign', '--force', '--timestamp', '--options', 'runtime', '--entitlements', entitlements,
        '--sign', identity, bundle)
    run('codesign', '--verify', '--deep', '--strict', bundle)


def notarize(image):
    identity = setting('AEGEAN_DEVELOPER_ID', r'Developer ID Application: .+ \([A-Z0-9]{10}\)')
    profile = setting('AEGEAN_NOTARY_PROFILE', r'[A-Za-z0-9_.-]+')
    run('codesign', '--timestamp', '--sign', identity, image)
    result = json.loads(subprocess.check_output(['xcrun', 'notarytool', 'submit', image, '--keychain-profile',
                                                 profile, '--wait', '--output-format', 'json']))
    print('Notarization', result['id'], result['status'])
    if result['status'] != 'Accepted':
        raise ValueError('Apple did not accept the disk image')
    run('xcrun', 'stapler', 'staple', image)


def verify_mac(image, bundle):
    run('xcrun', 'stapler', 'validate', image)
    run('codesign', '--verify', '--strict', image)
    run('spctl', '--assess', '--type', 'execute', '--verbose=2', bundle)
    for path in [image, bundle, *(bundle / 'Contents/Frameworks').glob('*.dylib')]:
        details = subprocess.check_output(['codesign', '-dv', '--verbose=4', path],
                                          stderr=subprocess.STDOUT, text=True)
        if 'Authority=' + os.environ['AEGEAN_DEVELOPER_ID'] + '\n' not in details or 'Timestamp=' not in details:
            raise ValueError(f'Unexpected signing identity or missing timestamp on {path}')


def sign_windows(exe):
    thumbprint = setting('AEGEAN_CERT_THUMBPRINT', '[A-Fa-f0-9]{40}')
    server = setting('AEGEAN_TIMESTAMP_URL', r'https?://[^\s]+')
    run('signtool', 'sign', '/sha1', thumbprint, '/fd', 'SHA256', '/tr', server, '/td', 'SHA256', exe)


def verify_windows(exe):
    run('signtool', 'verify', '/pa', '/v', exe)
    script = """$s = Get-AuthenticodeSignature -LiteralPath $env:AEGEAN_VERIFY_FILE
if ($s.Status -ne 'Valid' -or !$s.TimeStamperCertificate -or
    $s.SignerCertificate.Thumbprint -ne $env:AEGEAN_CERT_THUMBPRINT) { exit 1 }"""
    subprocess.run(['powershell.exe', '-NoProfile', '-NonInteractive', '-Command', script],
                   env=dict(os.environ, AEGEAN_VERIFY_FILE=str(exe)), check=True)


def signed_members(platform, inv, actual):
    """Only platform signature targets can change. Keep the unsigned inventory intact."""
    expected = {n: item['sha256'] for n, item in inv['members'].items()}
    if expected.keys() != actual.keys():
        raise ValueError('Signing changed the member list')
    main = 'Aegean Cities.exe' if platform == 'windows' else 'Contents/MacOS/Aegean Cities'
    allowed = {main}
    if platform == 'macos':
        allowed.add('Contents/_CodeSignature/CodeResources')
        allowed.update(n for n in expected if re.fullmatch(r'Contents/Frameworks/[^/]+\.dylib', n))
    changed = {n for n in expected if actual[n] != expected[n]}
    if main not in changed or not changed <= allowed:
        raise ValueError('Unexpected signing changes')
    return {name: actual[name] for name in sorted(changed)}
