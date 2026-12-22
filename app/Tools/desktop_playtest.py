"""Build a validated, already-pushed version on this Mac and Zeus, then publish it."""
from concurrent.futures import ThreadPoolExecutor
import json
import subprocess
import sys
import uuid

import playtest
import release

SSH = ['ssh', '-o', 'BatchMode=yes', '-o', 'ConnectTimeout=15', 'zeus']


def preflight(tag):
    info = release.identity(tag)
    revision = info['sourceRevision']
    release.require(sys.platform == 'darwin', 'Start the desktop playtest from macOS')
    release.require(not release.output('git', 'status', '--porcelain'), 'Start from a clean checkout')
    release.require(release.output('git', 'rev-parse', f'refs/tags/{tag}^{{commit}}') == revision,
                    'Check out the tagged commit first')
    release.require(release.output('gh', 'api', f'repos/{release.REPO}/commits/{tag}', '--jq', '.sha') == revision,
                    'Local and remote tags differ')
    draft = json.loads(release.output('gh', 'release', 'view', tag, '--repo', release.REPO,
                                      '--json', 'isDraft,targetCommitish,assets,body'))
    release.require(draft['isDraft'] and draft['targetCommitish'] == revision and not draft['assets'] and
                    f'<!-- aegean-desktop:{revision} -->' in draft['body'],
                    'Expected the empty desktop draft created by the validated tag workflow')
    release.require(not (release.ROOT / 'dist' / tag).exists(), 'Preserve or move the existing package folder first')
    return revision


def windows(tag, revision, folder):
    # All command arguments come from the checked numeric version, Git SHA and generated folder name.
    subprocess.run([*SSH, f'git -c core.autocrlf=false clone --no-checkout --depth 1 --branch {tag} '
                    f'https://github.com/{release.REPO}.git {folder} && cd {folder} && '
                    f'git checkout --detach {revision} && powershell -NoProfile -ExecutionPolicy Bypass '
                    f'-File app/Tools/desktop_release.ps1 -Tag {tag}'], check=True)


def collect(tag, folder):
    dest = release.ROOT / 'dist' / tag
    for name in ('windows.json', release.filename(tag, 'windows')):
        subprocess.run(['scp', '-o', 'BatchMode=yes', f'zeus:{folder}/dist/{tag}/{name}', dest / name], check=True)
    report = dest / 'windows-self-test.json'
    inventory = dest / 'windows-checks.json'
    for source, target in [('self-test.json', report), ('standalone/packages/windows-checks/inventory.json', inventory)]:
        subprocess.run(['scp', '-o', 'BatchMode=yes', f'zeus:{folder}/app/Logs/{source}', target], check=True)
    release.check_campaign_coverage(release.build.read(report))
    subprocess.run([sys.executable, release.APP / 'Tools/check_mechanics.py', report, '--inventory', inventory],
                   check=True)
    record = release.build.read(dest / 'windows.json')
    release.require(record['checksId'] == release.build.read(inventory)['buildId'], 'Wrong Windows check build')


def main(tag):
    revision = preflight(tag)
    folder = f'aegean-{tag}-{uuid.uuid4().hex[:10]}'
    print(f'Windows checkout on Zeus: {folder}', flush=True)
    with ThreadPoolExecutor(max_workers=1) as pool:
        remote = pool.submit(windows, tag, revision, folder)
        subprocess.run(['make', 'release', 'TAG=' + tag], cwd=release.ROOT, check=True)
        remote.result()
    release.require(preflight_revision(tag) == revision, 'Checkout changed during the builds')
    collect(tag, folder)
    playtest.publish(tag)


def preflight_revision(tag):
    release.require(not release.output('git', 'status', '--porcelain', '--untracked-files=no'),
                    'Tracked files changed during the builds')
    return release.identity(tag)['sourceRevision']


if __name__ == '__main__':
    main(sys.argv[1])
