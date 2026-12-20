"""Native desktop builds. Run from either wrapper or directly with Python 3.9+."""
import argparse
import json
import os
from pathlib import Path
import platform
import shutil
import subprocess
import sys
import tempfile
import time
import zipfile

import check_content as content

APP = Path(__file__).resolve().parents[1]
ROOT = APP.parent
LOG = APP / 'Logs'
WIN = sys.platform == 'win32'
HOST = 'windows' if WIN else 'macos'
VERSION = content.VERSION
EXE = 'Aegean Cities.exe'
OUTPUT = {'release': APP / 'Release', 'checks': APP / 'Build'}
ARCHIVES = {flavor: folder / ('Aegean-Cities-Windows-x64' + ('-checks' if flavor == 'checks' else '') + '.zip')
            for flavor, folder in OUTPUT.items()}


def read(path):
    return json.loads(path.read_bytes())


def run(*args, **kwargs):
    return subprocess.run(args, cwd=ROOT, check=True, **kwargs)


def receipt(flavor, target=HOST):
    return LOG / 'standalone/packages' / f'{target}-{flavor}' / 'expected.json'


def editor_path():
    if os.getenv('UNITY'):
        return Path(os.environ['UNITY']).resolve()
    if WIN:
        roots = [Path(os.environ['ProgramFiles']) / 'Unity/Hub/Editor',
                 Path(os.environ['LOCALAPPDATA']) / 'Unity/Editors']
        paths = [root / VERSION / 'Editor/Unity.exe' for root in roots]
        return next((p for p in paths if p.is_file()), paths[0])
    return Path('/Applications/Unity/Hub/Editor') / VERSION / 'Unity.app/Contents/MacOS/Unity'


def doctor(windows):
    editor = editor_path()
    if not editor.is_file():
        raise ValueError(f'Install Unity {VERSION} or set UNITY to its executable. Missing {editor}')
    home = content.unity_home(editor)
    if WIN:
        version = run(editor, '-version', capture_output=True, text=True, timeout=60).stdout.strip()
    else:
        version = run('/usr/libexec/PlistBuddy', '-c', 'Print :CFBundleShortVersionString',
                      editor.parents[1] / 'Info.plist', capture_output=True, text=True).stdout.strip().removeprefix('Unity version ')
        run('xcrun', '--find', 'clang++')
        for tool in ('lipo', 'codesign', 'zip'):
            if not shutil.which(tool):
                raise ValueError(f'Missing {tool}')
        if not (home / 'PlaybackEngines/MacStandaloneSupport').is_dir():
            raise ValueError('Install macOS build support')
    pin = (APP / 'ProjectSettings/ProjectVersion.txt').read_text().splitlines()[0].split()[-1]
    if version != VERSION or pin != VERSION:
        raise ValueError(f'Expected Unity {VERSION}, got {version!r} for project {pin}')
    if windows and not (home / 'PlaybackEngines/WindowsStandaloneSupport/Variations/win64_player_nondevelopment_mono').is_dir():
        raise ValueError('Install Windows x64 Mono build support')
    print(platform.platform(), editor, sys.executable, sys.version.split()[0], flush=True)
    print(f'Validated {len(content.validate(APP))} reviewed sources.', flush=True)
    return editor


def launch_release(binary):
    log = LOG / 'release-launch.log'
    log.unlink(missing_ok=True)
    with subprocess.Popen([binary, '-batchmode', '-logFile', log]) as player:
        try:
            end = time.monotonic() + 45
            while player.poll() is None and time.monotonic() < end:
                time.sleep(.25)
                if log.exists() and 'UnloadTime:' in log.read_text(encoding='utf8', errors='replace'):
                    time.sleep(2.5)
                    output = log.read_text(encoding='utf8', errors='replace')
                    if player.poll() is None and 'Exception:' not in output and 'Error:' not in output:
                        return
                    break
            raise ValueError(f'Release startup failed. See {log}')
        finally:
            if player.poll() is None:
                player.kill()


def package(stage):
    for flavor, directory in [('release', 'Release'), ('checks', 'Checks')]:
        folder = stage / directory
        expected = receipt(flavor, 'windows')
        content.load_receipt(APP, expected)
        for name, source in content.document_sources('windows').items():
            shutil.copyfile(APP / source, folder / name)
        for name in (EXE, 'UnityPlayer.dll', 'MonoBleedingEdge/EmbedRuntime/mono-2.0-bdwgc.dll'):
            if not (folder / name).is_file():
                raise ValueError(f'Missing {folder / name}')
        archive = stage / ARCHIVES[flavor].name
        with zipfile.ZipFile(archive, 'w', zipfile.ZIP_DEFLATED, compresslevel=3) as out:
            for path in sorted(folder.rglob('*')):
                rel = path.relative_to(folder)
                if any(p.endswith(('_BackUpThisFolder_ButDontShipItWithYourGame', '_BurstDebugInformation_DoNotShip')) for p in rel.parts):
                    continue
                if path.is_file():
                    out.write(path, rel.as_posix())
        content.reconcile(APP, expected, archive)
        if WIN:
            installed = stage / ('installed-' + flavor)
            with zipfile.ZipFile(archive) as z:
                z.extractall(installed)
            if flavor == 'release':
                launch_release(installed / EXE)
            else:
                shot = APP / 'shots/now.png'
                shot.parent.mkdir(exist_ok=True)
                shot.unlink(missing_ok=True)
                run(installed / EXE, '-screen-fullscreen', '0', '-screen-width', '1920', '-screen-height', '1080',
                    '--screenshot', shot, '-logFile', LOG / 'player-capture.log', timeout=90)
                if shot.stat().st_size < 1024:
                    raise ValueError('Empty screenshot')
    for archive in ARCHIVES.values():
        archive.parent.mkdir(exist_ok=True)
        (stage / archive.name).replace(archive)
        print(f'Published {archive}')


def build(editor, windows):
    target = 'Win64' if windows else 'OSXUniversal'
    method = 'CraftBuild.BuildWindows' if windows else 'CraftBuild.Build'
    log = LOG / ('build-windows.log' if windows else 'build.log')
    # Mac reconciliation rejects every unexpected sibling of Game.app.
    with tempfile.TemporaryDirectory(dir=APP / 'Build' if windows else LOG) as temp:
        print(f'Building {target}. See {log}', flush=True)
        run(editor, '-batchmode', '-quit', '-projectPath', APP, '-buildTarget', target,
            '-executeMethod', method, '-logFile', log,
            env=dict(os.environ, AEGEAN_WINDOWS_BUILD_DIR=temp))
        if windows:
            package(Path(temp))


def test():
    report = (ROOT / os.getenv('REPORT', 'app/Logs/self-test.json')).resolve()
    report.parent.mkdir(parents=True, exist_ok=True)
    with tempfile.TemporaryDirectory(dir=APP / 'Build') as temp:
        binary = APP / 'Build/Game.app/Contents/MacOS/Aegean Cities'
        if WIN:
            content.reconcile(APP, receipt('checks'), ARCHIVES['checks'])
            with zipfile.ZipFile(ARCHIVES['checks']) as z:
                z.extractall(temp)
            binary = Path(temp) / EXE
        with tempfile.NamedTemporaryFile(dir=report.parent, delete=False, suffix='.json') as f:
            fresh = Path(f.name)
        try:
            result = subprocess.run([binary, '--self-test', fresh, '-logFile', LOG / 'self-test.log'], timeout=1800)
            if not fresh.stat().st_size:
                raise ValueError('Player did not write a fresh self-test report')
            fresh.replace(report)
            result.check_returncode()
        finally:
            fresh.unlink(missing_ok=True)
        run(sys.executable, APP / 'Tools/check_mechanics.py', report,
            '--inventory', receipt('checks').with_name('inventory.json'))


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('command', choices=['doctor', 'build', 'build-windows', 'test', 'validate', 'qualify', 'compile', 'editor', 'play-check'])
    command = parser.parse_args().command
    os.environ.update(PYTHON=sys.executable, PYTHONUTF8='1')
    windows = WIN or command == 'build-windows'
    if command == 'qualify':
        from qualify import qualify
        return qualify()
    if command != 'test':
        editor = doctor(windows)
    LOG.mkdir(exist_ok=True)
    (APP / 'Build').mkdir(exist_ok=True)
    if command == 'editor':
        subprocess.Popen([editor, '-projectPath', APP, '-openfile', APP / 'Assets/Scenes/Aegean.unity'])
    if command == 'play-check':
        log = LOG / 'editor-play.log'
        log.unlink(missing_ok=True)
        run(editor, '-batchmode', '-projectPath', APP, '-executeMethod', 'CraftBuild.CheckEditorPlay',
            '-logFile', log, '--city-profile', LOG / 'play-profile', timeout=240)
        if 'Aegean scene initialized in Play mode.' not in log.read_text(encoding='utf8', errors='replace'):
            raise ValueError(f'Editor Play check missing. See {log}')
    if command == 'compile':
        run(editor, '-batchmode', '-quit', '-projectPath', APP, '-logFile', LOG / 'compile.log')
    if command in ('build', 'build-windows', 'validate'):
        build(editor, windows)
    if command in ('test', 'validate'):
        test()


if __name__ == '__main__':
    try:
        sys.exit(main())
    except (OSError, ValueError, KeyError, subprocess.SubprocessError, zipfile.BadZipFile) as error:
        sys.exit(f'Build workflow failed: {error}')
