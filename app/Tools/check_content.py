"""Validate reviewed sources and the complete standalone build input set."""
import argparse
import hashlib
import json
import re
import shutil
import stat
import subprocess
import zipfile
from pathlib import Path, PurePosixPath


def digest(path):
    with path.open("rb") as stream:
        return stream_digest(stream)


def stream_digest(stream):
    hasher = hashlib.sha256()
    for block in iter(lambda: stream.read(1024 * 1024), b''):
        hasher.update(block)
    return hasher.hexdigest()


def member_name(name):
    path = PurePosixPath(name)
    if (not name or path.is_absolute() or path.as_posix() != name or '..' in path.parts
            or '\\' in name or ':' in name or any(ord(char) < 32 for char in name)):
        raise ValueError(f'{name!r}: invalid member path')
    return name


def write_json(path, data):
    temp = path.with_name(path.name + '.tmp')
    temp.write_text(json.dumps(data, indent=2, ensure_ascii=False) + '\n', encoding='utf-8')
    temp.replace(path)



# The guide is the only reviewed input outside the Unity project.
GUIDE = '../README.md'


def validate(root, records_only=False):
    root = root.resolve()
    manifest = json.loads((root / 'content-manifest.json').read_text(encoding='utf-8-sig'))
    if manifest.get('version') != 1 or not isinstance(manifest.get('records'), list):
        raise ValueError('content-manifest.json: unsupported record format')
    records = {}
    members = {}
    guids = {}
    for record in manifest['records']:
        for field in ('id', 'creator', 'source', 'permission', 'credit', 'revision', 'transformation'):
            if not isinstance(record.get(field), str) or not record[field].strip():
                raise ValueError(f'{record.get("id")}: missing {field}')
        key = record['id']
        if key in records or not record.get('members'):
            raise ValueError(f'{key}: duplicate or empty record')
        records[key] = record
        for member in record['members']:
            name = member['path']
            if name == GUIDE:
                path = root.parent / 'README.md'
            else:
                path = root / member_name(name)
                if not path.resolve().is_relative_to(root):
                    raise ValueError(f'{name}: invalid member path')
            if name in members or not path.is_file() or path.is_symlink():
                raise ValueError(f'{name}: duplicate, missing or linked member')
            if digest(path) != member.get('sha256'):
                raise ValueError(f'{name}: differs from reviewed source')
            members[name] = key
            if name.startswith('Assets/'):
                meta = Path(str(path) + '.meta')
                if not meta.is_file() or meta.is_symlink() or digest(meta) != member.get('metaSha256'):
                    raise ValueError(f'{name}: missing or changed import metadata')
                match = re.search(r'^guid: ([a-f0-9]{32})$', meta.read_text(encoding='utf-8-sig'), re.M)
                if not match or match[1] != member.get('guid') or match[1] in guids:
                    raise ValueError(f'{name}: invalid or duplicate asset GUID')
                guids[match[1]] = name
            if path.suffix in ('.cs', '.mm'):
                if member.get('lines') != [1, len(path.read_text(encoding='utf-8-sig').splitlines())]:
                    raise ValueError(f'{name}: compiled source range incomplete')
    for key, record in records.items():
        for dependency in record['dependencies']:
            if dependency not in records:
                raise ValueError(f'{key}: unknown dependency {dependency}')
        for output in record['derivedOutputs']:
            if output not in members:
                raise ValueError(f'{key}: missing reviewed output {output}')
    if not records_only:
        expected = set(manifest['required']) | {
            'Assets/Scenes/Aegean.unity', 'Assets/Editor/CraftBuild.cs', 'Assets/Resources/Starts.json',
            'Assets/Resources/Landscapes/Argolid.json', 'Assets/Resources/Layouts/Thebes.json',
            'Tools/check_content.py', 'Tools/build.py', 'Tools/qualify.py', 'Tools/build_windows.sh', 'Tools/package_launcher.sh',
            'Tools/QuietLaunch.mm', GUIDE, 'mechanics.json', *NOTICES.values()
        }
        for folder in ('Assets', 'Packages', 'ProjectSettings'):
            for path in (root / folder).rglob('*'):
                if path.is_symlink():
                    raise ValueError(f'{path}: linked project input')
                if path.is_file() and path.suffix != '.meta' and path.name != '.DS_Store':
                    expected.add(path.relative_to(root).as_posix())
        for name in sorted(expected):
            if name not in members:
                raise ValueError(f'{name}: no reviewed content record')
    return members


VERSION = '6000.6.10f1'
NOTICES = {platform: f'Notices/Player-{name}-Mono-{VERSION}.pdf'
           for platform, name in [('macos', 'macOS'), ('windows', 'Windows')]}
BUILTINS = {'Library/unity default resources', 'Resources/unity_builtin_extra', 'Library/unity editor resources'}
UNITY_RECORD = 'desktop-toolchain'


def reviewed_contributions(root, raw, members):
    """Resolve Unity's build-time dependency closure and each serialized object."""
    manifest = json.loads((root / 'content-manifest.json').read_text(encoding='utf-8-sig'))
    guids = {member['path']: member['guid'] for record in manifest['records']
             for member in record['members'] if 'guid' in member}
    modules = json.loads((root / 'Packages/packages-lock.json').read_text(encoding='utf-8-sig'))['dependencies']
    for module, dep in modules.items():
        if dep['source'] != 'builtin' or dep['version'] != '1.0.0':
            raise ValueError(f'{module}: unreviewed Unity module origin or version')

    def origin(path, guid=None):
        if path in members:
            if guid and guids.get(path) != guid:
                raise ValueError(f'{path}: packed source GUID {guid} differs from reviewed GUID')
            return members[path]
        if path in BUILTINS:
            return UNITY_RECORD
        # Built-in package TypeScript/compilation markers may appear in scene dependencies.
        if any(path == f'Packages/{module}/package.ModuleCompilationTrigger' for module in modules):
            return UNITY_RECORD
        raise ValueError(f'{path!r} (GUID {guid}): unknown Unity dependency or packed object origin')

    dependencies = set(raw['dependencies'])
    for path in dependencies:
        origin(path)
    required_resources = {path for path in members if path.startswith('Assets/Resources/')}
    missing = required_resources - dependencies
    if missing:
        raise ValueError(f'{min(missing)}: missing from Unity dependency closure')
    packed_sources = {}
    packed_names = set()
    for packed in raw['packed']:
        name = member_name(packed['name'])
        packed_names.add(name)
        for item in packed['objects']:
            path = item['path']
            # The player serializes its dependency list as a generated PreloadData object.
            generated_preload = (name in {'globalgamemanagers.assets', 'sharedassets0.assets'}
                                 and item['type'] == 'UnityEngine.PreloadData' and item['objectId'] == '1'
                                 and not path and item['guid'] == '0' * 32)
            splash = (name, path, item['type'], item['objectId']) in {
                ('globalgamemanagers.assets', 'Built-in Texture2D: Splash Screen Unity Logo', 'UnityEngine.Texture2D', '3'),
                ('globalgamemanagers.assets.resS', 'Built-in Texture2D: Splash Screen Unity Logo', 'UnityEngine.Texture2D', '0'),
                ('globalgamemanagers.assets', 'Built-in Sprite: ', 'UnityEngine.Sprite', '26'),
                ('globalgamemanagers.assets', 'Built-in Sprite: ', 'UnityEngine.Sprite', '30'),
            } and item['guid'] == '0' * 32
            key = UNITY_RECORD if generated_preload or splash else origin(path, item['guid'])
            item['record'] = key
            packed_sources[path] = key
    # Unity can strip Scene container wrappers or importer-only sources. Every loose
    # Resources asset, including the models reached only through string lookup, must appear.
    missing = required_resources - packed_sources.keys()
    if missing:
        raise ValueError(f'{min(missing)}: missing from Unity packed objects')
    if not packed_names or not any(path.startswith('Assets/') for path in packed_sources):
        raise ValueError('Missing detailed Unity packed-object report')
    return packed_names


def document_sources(platform):
    notice = NOTICES[platform]
    return {'Player Guide.md': GUIDE, Path(notice).name: notice}


def install_documents(root, platform, destination):
    # Mac rebuilds reuse the output folder. Retire only the previous generated copy.
    root = root.resolve()
    old = destination / 'Credits.md'
    if (destination.resolve() in (root / 'Build', root / 'Release') and old.is_file()
            and not old.is_symlink() and digest(old) == 'df7e44f0bd05b9e499c5de42e0679bc16c2862ea16ab7adc53b5da0182902ada'):
        old.unlink()
    for name, source in document_sources(platform).items():
        shutil.copyfile(root / source, destination / name)


def unity_home(executable):
    path = executable.resolve()
    if path.name.lower() == 'unity.exe' and path.parent.name == 'Editor' and path.parents[1].name == VERSION:
        return path.parent / 'Data'
    bundle = next((p for p in (path, *path.parents) if p.name == 'Unity.app'), None)
    if not bundle or bundle.parent.name != VERSION:
        raise ValueError(f'{path}: expected the pinned Unity {VERSION} installation')
    return bundle.parent


def classify_file(name, item, raw, root, editor, members, packed_names):
    """Apply the build transform or the pinned vendor source for this exact output."""
    platform = raw['platform']
    mac = platform == 'macos'
    prefix = 'Contents/Resources/Data/' if mac else 'Aegean Cities_Data/'
    data = name.removeprefix(prefix) if name.startswith(prefix) else ''
    settings = members['ProjectSettings/ProjectSettings.asset']
    icon = members['Assets/Generated/AegeanIcon.png']
    if data == 'StreamingAssets/mechanics.json' and raw['flavor'] == 'checks':
        if item['sha256'] != raw['sheetSha256']:
            raise ValueError(f'{name}: verification sheet differs from reviewed target')
        return [members['mechanics.json']]
    if data == 'Managed/Assembly-CSharp.dll':
        roots = ('Assets/Scripts/', 'Assets/BuildChecks/') if raw['flavor'] == 'checks' else ('Assets/Scripts/',)
        return sorted({record for p, record in members.items() if p.startswith(roots) and p.endswith('.cs')})
    if name == ('Contents/MacOS/Aegean Cities' if mac else 'Aegean Cities.exe'):
        return [UNITY_RECORD, settings, icon]
    if mac and name in ('Contents/Info.plist', 'Contents/_CodeSignature/CodeResources',
                        'Contents/Resources/DefaultPreferences.plist', 'Contents/Resources/PrivacyInfo.xcprivacy'):
        return [UNITY_RECORD, settings]
    if mac and name == 'Contents/Resources/PlayerIcon.icns':
        return [icon, UNITY_RECORD]
    if data in ('app.info', 'boot.config', 'ScriptingAssemblies.json', 'RuntimeInitializeOnLoads.json'):
        return [settings, members['Assets/Editor/CraftBuild.cs'], UNITY_RECORD]
    if data == 'Resources/unity_builtin_extra' and item['role'] == 'BuiltInShaders':
        # BuildPipeline compiles the pinned editor's built-in shaders for the target,
        # with variant stripping and inclusion governed by GraphicsSettings.
        return [UNITY_RECORD, members['ProjectSettings/GraphicsSettings.asset'], 'unity.json#BuiltInShaders']
    # Packed-file entries may use the serialized basename or its full Unity build path.
    if data and (data in {'globalgamemanagers', 'globalgamemanagers.assets', 'globalgamemanagers.assets.resS',
                          'level0', 'resources.assets', 'resources.assets.resS', 'resources.resource',
                          'sharedassets0.assets', 'sharedassets0.assets.resS', 'Resources/unity_builtin_extra'}):
        logical = data.removesuffix('.resS')
        if logical == 'resources.resource':
            logical = 'resources.assets'
        if logical != 'globalgamemanagers' and logical not in packed_names and PurePosixPath(logical).name not in {
                PurePosixPath(p).name for p in packed_names}:
            raise ValueError(f'{name}: Unity packed-object report does not account for {logical}')
        return [UNITY_RECORD, 'unity.json#packed']

    support = editor / 'PlaybackEngines' / ('MacStandaloneSupport' if mac else 'WindowsStandaloneSupport')
    scripting = editor if editor.name == 'Data' else editor / 'Unity.app/Contents/Resources/Scripting'
    variations = support / 'Variations'
    candidates = []
    if data.startswith('Managed/') and data.count('/') == 1 and data.endswith('.dll'):
        assembly = PurePosixPath(data).name
        profile = scripting / 'MonoBleedingEdge/lib/mono' / ('unityjit-macos' if mac else 'unityjit-win32')
        candidates.extend([variations / 'mono/Managed' / assembly, profile / assembly, profile / 'Facades' / assembly,
                           scripting / 'BCLExtensions/runtime/netstandard2.1' / assembly])
    elif mac:
        candidates.extend(variations / f'macos_{arch}_player_nondevelopment_mono/UnityPlayer.app' / name
                          for arch in ('x64arm64', 'arm64', 'x64'))
        if name.startswith('Contents/MonoBleedingEdge/'):
            candidates.append(support / name.removeprefix('Contents/'))
        if name.startswith('Contents/Resources/MainMenu.nib/'):
            candidates.append(support / 'Source/Player/MacPlayer/MacPlayerEntryPoint' / name.removeprefix('Contents/'))
    else:
        variation = variations / 'win64_player_nondevelopment_mono'
        candidates.append(variation / (f'Data/{data}' if data else name))
        if name == 'D3D12/D3D12Core.dll':
            candidates.append(support / 'External/AgilitySDK/x64/D3D12Core.dll')
    for candidate in candidates:
        if candidate.is_file() and digest(candidate) == item['sha256']:
            return [UNITY_RECORD, candidate.relative_to(editor).as_posix()]
    raise ValueError(f'{name}: unaccounted for by packed objects, compiled sources or exact vendor bytes')


def prepare(root, path, editor, members):
    raw = json.loads(path.read_text(encoding='utf-8-sig'))
    if (raw['platform'] not in NOTICES or raw['flavor'] not in ('checks', 'release') or raw['editor'] != VERSION
            or not re.fullmatch('[0-9a-f]{32}', raw['buildId']) or raw['buildId'] == '0' * 32):
        raise ValueError(f'{path}: invalid build identity')
    if raw['manifestSha256'] != digest(root / 'content-manifest.json') or raw['sheetSha256'] != digest(root / 'mechanics.json'):
        raise ValueError('Build inputs differ from Unity build evidence')
    packed_names = reviewed_contributions(root, raw, members)
    output = {}
    for item in raw['files']:
        name = member_name(item['path'])
        if name in output or not re.fullmatch('[0-9a-f]{64}', item['sha256']):
            raise ValueError(f'{name}: invalid or repeated output in Unity report')
        origins = classify_file(name, item, raw, root, editor, members, packed_names)
        output[name] = {'sha256': item['sha256'], 'sources': origins, 'role': item['role']}
    prefix = 'Contents/Resources/Data/' if raw['platform'] == 'macos' else 'Aegean Cities_Data/'
    if raw['flavor'] == 'checks' and prefix + 'StreamingAssets/mechanics.json' not in output:
        raise ValueError('Missing packaged verification sheet')
    for name in ['Managed/Assembly-CSharp.dll', 'resources.assets', 'level0', 'globalgamemanagers']:
        if prefix + name not in output:
            raise ValueError(f'{name}: missing from Unity report')
    for name, source in document_sources(raw['platform']).items():
        if name in output:
            raise ValueError(f'{name}: document collides with player file')
        output[name] = {'sha256': digest(root / source), 'sources': [members[source]], 'role': 'accompanying document'}
    revision = subprocess.run(['git', '-C', str(root), 'rev-parse', 'HEAD'], capture_output=True, text=True)
    expected = {key: raw[key] for key in ('buildId', 'platform', 'flavor', 'editor', 'manifestSha256', 'sheetSha256')}
    expected.update(sourceRevision=revision.stdout.strip() if revision.returncode == 0 else raw['manifestSha256'],
                    unityReportSha256=digest(path), records=sorted(set(members.values())), members=output)
    # Keep the original unaltered report as a second source when examining serialized contributions.
    write_json(path.with_name('packed.json'), raw['packed'])
    expected['packedSha256'] = digest(path.with_name('packed.json'))
    write_json(path.with_name('expected.json'), expected)
    return len(output)


def load_receipt(root, path):
    receipt = json.loads(path.read_text(encoding='utf-8-sig'))
    if receipt['manifestSha256'] != digest(root / 'content-manifest.json'):
        raise ValueError(f'{path}: this receipt belongs to another content review')
    for field, filename in [('unityReportSha256', 'unity.json'), ('packedSha256', 'packed.json')]:
        if receipt[field] != digest(path.with_name(filename)):
            raise ValueError(f'{filename}: build evidence changed')
    return receipt


def zip_hashes(path, expected):
    if not path.is_file():
        raise ValueError(f'{path}: Windows ZIP missing')
    result = {}
    names = set()
    with zipfile.ZipFile(path) as archive:
        for entry in archive.infolist():
            name = member_name(entry.filename.removesuffix('/'))
            if name.casefold() in names:
                raise ValueError(f'{name}: repeated ZIP member')
            names.add(name.casefold())
            if entry.is_dir():
                if not any(member.startswith(name + '/') for member in expected):
                    raise ValueError(f'{name}: unaccounted for ZIP directory')
                continue
            mode = entry.external_attr >> 16
            if stat.S_ISLNK(mode) or name not in expected:
                raise ValueError(f'{name}: unaccounted for ZIP member')
            with archive.open(entry) as stream:
                result[name] = stream_digest(stream)
    return result


def mac_hashes(bundle, receipt):
    if not bundle.is_dir():
        raise ValueError(f'{bundle}: macOS bundle missing')
    result = {}
    for path in bundle.rglob('*'):
        if path.is_symlink():
            raise ValueError(f'{path}: unaccounted for symbolic link')
        if path.is_file():
            result[path.relative_to(bundle).as_posix()] = digest(path)
    docs = document_sources('macos')
    # The Windows product is a separate deliverable in this output directory.
    other = 'Aegean-Cities-Windows-x64' + ('-checks' if receipt['flavor'] == 'checks' else '') + '.zip'
    for path in bundle.parent.iterdir():
        if path == bundle or path.name in {other, '.DS_Store'}:
            continue
        if path.name not in docs or not path.is_file() or path.is_symlink():
            raise ValueError(f'{path.name}: unaccounted for adjacent macOS package member')
        result[path.name] = digest(path)
    return result


def reconcile(root, path, artifact):
    receipt = load_receipt(root, path)
    expected = receipt['members']
    if receipt['platform'] == 'windows':
        actual = zip_hashes(artifact, expected)
        outer = digest(artifact)
    else:
        actual = mac_hashes(artifact, receipt)
        subprocess.run(['/usr/bin/codesign', '--verify', '--strict', str(artifact)], check=True)
        if receipt['flavor'] == 'checks':
            signing = json.loads(path.with_name('launcher.json').read_text(encoding='utf-8-sig'))
            if signing['buildId'] != receipt['buildId'] or signing['expectedSha256'] != digest(path):
                raise ValueError('Launcher receipt belongs to a different build')
            for name in ('Contents/MacOS/Aegean Cities', 'Contents/_CodeSignature/CodeResources'):
                expected[name] = {**expected[name], 'sha256': signing['members'][name],
                                  'sources': ['Tools/QuietLaunch.mm', 'Tools/package_launcher.sh', UNITY_RECORD]}
        canonical = json.dumps(actual, sort_keys=True, separators=(',', ':')).encode()
        outer = hashlib.sha256(canonical).hexdigest()
    for name in sorted(actual.keys() | expected.keys()):
        if name not in expected:
            raise ValueError(f'{name}: unaccounted for package member')
        if name not in actual:
            raise ValueError(f'{name}: missing package member')
        if actual[name] != expected[name]['sha256']:
            raise ValueError(f'{name}: packaged bytes differ from reviewed build output')
    receipt.update(artifact=artifact.name, artifactSha256=outer, expectedSha256=digest(path),
                   documents=list(document_sources(receipt['platform'])), memberCount=len(actual))
    write_json(path.with_name('inventory.json'), receipt)
    return len(actual)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--project', type=Path, default=Path(__file__).resolve().parents[1])
    actions = parser.add_mutually_exclusive_group()
    actions.add_argument('--records-only', action='store_true', help='audit recorded sources during authoring')
    actions.add_argument('--prepare', type=Path, help='bind Unity packed-object/output report to reviewed inputs')
    actions.add_argument('--install-docs', type=Path, help='install platform documents beside the staged player')
    actions.add_argument('--reconcile', type=Path, help='reconcile final ZIP or signed .app against expected.json')
    parser.add_argument('--artifact', type=Path)
    parser.add_argument('--destination', type=Path)
    parser.add_argument('--editor', type=Path)
    args = parser.parse_args()
    root = args.project.resolve()
    try:
        members = validate(root, args.records_only)
        if args.prepare:
            if args.editor is None:
                parser.error('--prepare requires --editor')
            count = prepare(root, args.prepare, unity_home(args.editor), members)
            print(f'Reviewed {count} expected package files.')
        elif args.install_docs:
            if not args.destination or not args.destination.is_dir():
                parser.error('--install-docs requires an existing --destination')
            receipt = load_receipt(root, args.install_docs)
            install_documents(root, receipt['platform'], args.destination)
        elif args.reconcile:
            if not args.artifact:
                parser.error('--reconcile requires --artifact')
            count = reconcile(root, args.reconcile, args.artifact)
            print(f'Reconciled {count} final files in {args.artifact}.')
        else:
            print(f'Validated {len(members)} reviewed source files.')
    except (KeyError, ValueError, OSError, TypeError, zipfile.BadZipFile, subprocess.CalledProcessError) as error:
        parser.exit(1, f'Content review failed: {error}\n')


if __name__ == '__main__':
    main()
