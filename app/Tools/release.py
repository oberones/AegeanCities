"""Build and verify distribution candidates. Never create tags or publish releases."""
import argparse
import json
from pathlib import Path
import plistlib
import re
import shutil
import struct
import subprocess
import sys
import tempfile
import time
import zipfile

import build
import distribution_signing as signing
import check_content as content

ROOT = build.ROOT
APP = build.APP
TARGETS = {'macos': 'macOS-Universal.dmg', 'windows': 'Windows-x64.zip'}
REPO = 'oberones/AegeanCities'
NUMBER = r'(?:0|[1-9][0-9]*)'


def require(ok, message):
    if not ok:
        raise ValueError(message)


def output(*cmd):
    return subprocess.check_output(cmd, cwd=ROOT, text=True).strip()


def version(tag):
    require(re.fullmatch(rf'v{NUMBER}\.{NUMBER}\.{NUMBER}', tag), 'Expected a stable vMAJOR.MINOR.PATCH tag')
    return tag[1:]


def identity(tag):
    settings = (APP / 'ProjectSettings/ProjectSettings.asset').read_text()
    require(f'  bundleVersion: {version(tag)}\n' in settings, 'Tag differs from the Unity version')
    number = re.search(r'^  buildNumber:\n    Standalone: ([1-9][0-9]*)$', settings, re.M)
    require(number, 'Expected a positive standalone build number')
    return dict(version=tag[1:], buildNumber=int(number[1]), sourceRevision=output('git', 'rev-parse', 'HEAD'),
                manifestSha256=content.digest(APP / 'content-manifest.json'))


def filename(tag, platform):
    return f'Aegean-Cities-{version(tag)}-{TARGETS[platform]}'


def receipt(platform, flavor, info):
    path = build.receipt(flavor, platform)
    expected = content.load_receipt(APP, path)
    inv = build.read(path.with_name('inventory.json'))
    require(inv['memberCount'] == len(inv['members']), 'Wrong inventory count')
    require(inv['expectedSha256'] == content.digest(path), 'Receipt changed')
    for key, value in dict(platform=platform, flavor=flavor, editor=content.VERSION,
                           sourceRevision=info['sourceRevision'], manifestSha256=info['manifestSha256'],
                           sheetSha256=content.digest(APP / 'mechanics.json')).items():
        require(inv[key] == expected[key] == value, f'Wrong {flavor} {key}')
    return inv


def check_artifact(platform, artifact, inv):
    # Reconciliation writes an inventory. Never overwrite the build evidence.
    with tempfile.TemporaryDirectory() as temp:
        copy = Path(temp) / 'receipt'
        shutil.copytree(build.receipt('release', platform).parent, copy)
        content.reconcile(APP, copy / 'expected.json', artifact)
        require(build.read(copy / 'inventory.json') == inv, 'Final release inventory differs')


def check_mac(bundle, info):
    plist = plistlib.loads((bundle / 'Contents/Info.plist').read_bytes())
    require(plist['CFBundleShortVersionString'] == info['version'] and
            plist['CFBundleVersion'] == str(info['buildNumber']), 'Wrong Mac version')
    require(plist['CFBundleIdentifier'] == 'local.coastal.aegeancities', 'Unexpected bundle identifier')
    binary = bundle / 'Contents/MacOS/Aegean Cities'
    require(set(output('lipo', '-archs', binary).split()) == {'arm64', 'x86_64'}, 'Expected universal app')
    subprocess.run(['codesign', '--verify', '--strict', '--deep', bundle], check=True)


def smoke_install(executable):
    """Launch a disposable installation and check Unity startup without touching real saves."""
    with tempfile.TemporaryDirectory() as temp:
        profile = Path(temp).resolve()
        log = profile / 'startup.log'
        args = [executable, '-batchmode', '--city-profile', profile, '-logFile', log]
        with subprocess.Popen(args, cwd=executable.parent, stdout=subprocess.DEVNULL) as player:
            try:
                deadline = time.monotonic() + 45
                while player.poll() is None and time.monotonic() < deadline:
                    if log.exists() and 'UnloadTime:' in log.read_text(errors='replace'):
                        time.sleep(2.5)
                        result = log.read_text(errors='replace')
                        require(player.poll() is None and 'Exception:' not in result and 'Error:' not in result,
                                'Installed player failed startup')
                        print('Installed player startup passed')
                        return
                    time.sleep(.25)
                raise ValueError('Installed player did not reach startup')
            finally:
                if player.poll() is None:
                    player.kill()


def mac_image(path, info, inv, create, signed):
    changed = {}
    bundle = APP / 'Release/Aegean Cities.app'
    if create:
        check_mac(bundle, info)
        check_artifact('macos', bundle, inv)
        with tempfile.TemporaryDirectory() as temp:
            stage = Path(temp)
            subprocess.run(['ditto', bundle, stage / bundle.name], check=True)
            if signed:
                signing.sign_mac(stage / bundle.name)
            for name in content.document_sources('macos'):
                shutil.copyfile(bundle.parent / name, stage / name)
            subprocess.run(['hdiutil', 'create', '-quiet', '-format', 'UDZO', '-fs', 'HFS+',
                            '-volname', 'Aegean Cities', '-srcfolder', stage, path], check=True)
        if signed:
            signing.notarize(path)
    subprocess.run(['hdiutil', 'verify', '-quiet', path], check=True)
    with tempfile.TemporaryDirectory() as temp:
        mount = Path(temp) / 'image'
        subprocess.run(['hdiutil', 'attach', '-readonly', '-nobrowse', '-mountpoint', mount, path], check=True)
        try:
            # HFS+ can add volume metadata. Compare the entire player and adjacent documents.
            allowed = {bundle.name, *content.document_sources('macos'), '.fseventsd', '.Trashes',
                       '.Spotlight-V100', '.DS_Store', '.HFS+ Private Directory Data\r'}
            require(all(p.name in allowed and not p.is_symlink() for p in mount.iterdir()), 'Extra DMG content')
            installed = Path(temp) / 'installed'
            installed.mkdir()
            for name in [bundle.name, *content.document_sources('macos')]:
                subprocess.run(['ditto', mount / name, installed / name], check=True)
            check_mac(installed / bundle.name, info)
            if signed:
                signing.verify_mac(path, installed / bundle.name)
                changed = signing.signed_members('macos', inv, content.mac_hashes(installed / bundle.name, inv))
            else:
                check_artifact('macos', installed / bundle.name, inv)
            smoke_install(installed / bundle.name / 'Contents/MacOS/Aegean Cities')
        finally:
            subprocess.run(['hdiutil', 'detach', mount], check=True)
    return changed


def windows_zip(path, inv, create, signed=False):
    original = build.ARCHIVES['release']
    if create:
        check_artifact('windows', original, inv)
        if signed:
            with tempfile.TemporaryDirectory() as temp:
                with zipfile.ZipFile(original) as z:
                    z.extractall(temp)
                signing.sign_windows(Path(temp) / build.EXE)
                with zipfile.ZipFile(path, 'w', zipfile.ZIP_DEFLATED) as z:
                    for name in sorted(inv['members']):
                        z.write(Path(temp) / name, name)
        else:
            shutil.copyfile(original, path)
    if not signed:
        require(content.digest(path) == inv['artifactSha256'], 'Windows ZIP changed')
    with zipfile.ZipFile(path) as archive:
        require(archive.testzip() is None, 'CRC failure')
        require(len(archive.namelist()) == inv['memberCount'], 'Unexpected ZIP entry count')
    actual = content.zip_hashes(path, inv['members'])
    if signed:
        return signing.signed_members('windows', inv, actual)
    require(actual == {n: row['sha256'] for n, row in inv['members'].items()}, 'Windows contents changed')
    return {}


def check_windows_architecture(exe):
    with exe.open('rb') as stream:
        require(stream.read(2) == b'MZ', 'Expected a Windows executable')
        stream.seek(60)
        address = stream.read(4)
        require(len(address) == 4, 'Invalid PE header')
        stream.seek(struct.unpack('<I', address)[0])
        require(stream.read(6) == b'PE\x00\x00\x64\x86', 'Expected Windows x64')


def check_campaign_coverage(report):
    # check_mechanics verifies the target sheet, player build, campaign runs and all pass flags.
    steps = {row['step']: row for row in report['steps']}
    for name in ('Atlantean workshop', 'Resume a pending rescue', 'Departure checkpoint'):
        require(steps.get(name, {}).get('passed') is True, f'Missing successful player check: {name}')
    resume = steps.get('save and quit, relaunch and continue', {})
    require(resume.get('passed') is True and resume.get('detail', '').startswith('13 checkpoints opened '),
            'Expected all 13 campaign and free play checkpoints to reopen')


def package(tag, dest, create, signed=False):
    require(sys.platform in ('darwin', 'win32'), 'Packaging requires a native desktop host')
    platform = build.HOST
    info = identity(tag)
    content.validate(APP)
    release = receipt(platform, 'release', info)
    checks = receipt(platform, 'checks', info)
    check_campaign_coverage(build.read(build.LOG / 'self-test.json'))
    require(release['buildId'] != checks['buildId'], 'Checks and release IDs must differ')
    require(not any(name.endswith('StreamingAssets/mechanics.json') for name in release['members']),
            'A verification sheet is present in the release')
    require(any(name.endswith('StreamingAssets/mechanics.json') for name in checks['members']),
            'Missing verification sheet')
    build.run(sys.executable, APP / 'Tools/check_mechanics.py', build.LOG / 'self-test.json',
              '--inventory', build.receipt('checks').with_name('inventory.json'))
    name = filename(tag, platform)
    path = dest / name
    record = dest / (platform + '.json')
    if not create:
        require(build.read(record)['sha256'] == content.digest(path), 'Package changed since creation')
    if create:
        dest.mkdir(parents=True, exist_ok=True)
        require(not path.exists() and not record.exists(), 'Use an empty output directory for a new build')
    with tempfile.TemporaryDirectory(dir=dest) as temp:
        target = Path(temp) / name if create else path
        if platform == 'macos':
            changed = mac_image(target, info, release, create, signed)
        else:
            changed = windows_zip(target, release, create, signed)
            installed = Path(temp) / 'installed'
            with zipfile.ZipFile(target) as archive:
                archive.extractall(installed)
            check_windows_architecture(installed / build.EXE)
            if signed:
                signing.verify_windows(installed / build.EXE)
            require(all(content.digest(installed / name) == changed.get(name, entry['sha256'])
                        for name, entry in release['members'].items()), 'Installed Windows bytes differ')
            smoke_install(installed / build.EXE)
        if create:
            target.replace(path)
    metadata = dict(info, platform=platform, file=name, bytes=path.stat().st_size, sha256=content.digest(path),
                    buildId=release['buildId'], checksId=checks['buildId'], memberCount=release['memberCount'],
                    artifactSha256=release['artifactSha256'], distributionSigned=signed)
    if signed:
        metadata['signedMembers'] = changed
    if create:
        content.write_json(record, metadata)
    require(build.read(record) == metadata, 'Candidate metadata changed')
    print(name, metadata['sha256'])


def assets(tag, dest, info, signed=False):
    items = []
    for platform in TARGETS:
        data = build.read(dest / (platform + '.json'))
        name = filename(tag, platform)
        for k, v in dict(info, platform=platform, file=name, distributionSigned=signed).items():
            require(data[k] == v, f'{platform} mismatched {k}')
        path = dest / name
        require(path.is_file() and not path.is_symlink() and path.stat().st_size == data['bytes'] > 0
                and content.digest(path) == data['sha256'], f'Invalid package {name}')
        require(all(re.fullmatch('[0-9a-f]{32}', data[k]) for k in ('buildId', 'checksId'))
                and data['buildId'] != data['checksId'], 'Invalid build identities')
        if signed:
            require(data.get('signedMembers'), 'Missing signing inventory')
        items.append(data)
    return items


def assemble(tag, dest, info, signed=False, *, prerelease=False):
    items = assets(tag, dest, info, signed)
    manifest = dest / 'release.json'
    # Use LF on every host so a resumed upload produces the same manifest digest.
    descriptor = dict(info, schema=1, product='Aegean Cities', tag=tag, draft=not prerelease, packages=items)
    if prerelease:
        descriptor["prerelease"] = True
    manifest.write_bytes((json.dumps(descriptor, sort_keys=True, indent=2) + '\n').encode('utf-8'))
    files = [dest / item['file'] for item in items] + [manifest]
    sums = dest / 'SHA256SUMS'
    sums.write_bytes(''.join(f'{content.digest(p)}  {p.name}\n' for p in files).encode())
    return files + [sums]


def upload(tag, files, revision):
    # Only the tag workflow creates drafts. Never replace an existing release or asset.
    remote = json.loads(output('gh', 'api', f'repos/{REPO}/commits/{tag}'))
    require(remote['sha'] == revision, 'Remote tag differs from this checkout')
    drafts = json.loads(output('gh', 'api', '--paginate', '--slurp', f'repos/{REPO}/releases'))
    matches = [r for page in drafts for r in page if r['tag_name'] == tag]
    require(len(matches) == 1 and matches[0]['draft'] and matches[0]['target_commitish'] == revision,
            'Expected the tag workflow draft at this revision')
    release = matches[0]
    expected = {p.name: 'sha256:' + content.digest(p) for p in files}
    present = {r['name']: r['digest'] for r in release['assets']}
    require(present.items() <= expected.items(), 'Draft contains unexpected or changed assets')
    for path in files:
        if path.name not in present:
            subprocess.run(['gh', 'release', 'upload', tag, path, '--repo', REPO], check=True)
    result = json.loads(output('gh', 'api', f"repos/{REPO}/releases/{release['id']}"))
    require(result['draft'] and {r['name']: r['digest'] for r in result['assets']} == expected,
            'Remote draft verification failed')


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('command', choices=['check-tag', 'package', 'verify', 'assemble', 'upload'])
    parser.add_argument('tag')
    parser.add_argument('--out', type=Path)
    parser.add_argument('--signed', action='store_true', help='Use distribution signing and notarization')
    args = parser.parse_args()
    info = identity(args.tag)
    base = ROOT / 'dist'
    if args.signed:
        base = base / 'signed'
    dest = (args.out or base / args.tag).resolve()
    if args.command == 'check-tag':
        print(json.dumps(info))
    elif args.command in ('package', 'verify'):
        package(args.tag, dest, args.command == 'package', args.signed)
    else:
        files = assemble(args.tag, dest, info, args.signed)
        print(files[-1].read_text())
        if args.command == 'upload':
            upload(args.tag, files, info['sourceRevision'])


if __name__ == '__main__':
    try:
        main()
    except (ValueError, OSError, KeyError, subprocess.CalledProcessError, zipfile.BadZipFile) as error:
        sys.exit(f'Distribution failed: {error}')
