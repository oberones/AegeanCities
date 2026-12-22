"""Publish a verified pair of unsigned desktop packages as a GitHub prerelease."""
import json
import sys

import release


def notes(tag):
    base = f'https://github.com/{release.REPO}/releases/download/{tag}'
    mac = release.filename(tag, 'macos')
    win = release.filename(tag, 'windows')
    return f"""**Unsigned playtest builds.** The Mac app has no Developer ID signature or Apple notarization. The Windows executable is unsigned. Your operating system may warn you or block launch.

## Download and install

- [macOS Universal]({base}/{mac}) — Open the DMG and copy Aegean Cities and its documents to a local folder.
- [Windows x64]({base}/{win}) — Extract the entire ZIP to a new folder and open **Aegean Cities.exe**.

Both downloads include the player guide. Back up existing saves before testing. Earlier campaign saves may be incompatible.

## What to try

Follow Mycenae through seven chapters to Troy, or lead Atlantis through six campaigns. Build temples, settle colonies and evacuate the capital. A successful rescue lets you start a separate refugee settlement in Free Play.

Try saving with **F5**, quitting and reopening your city through **Load Saved Game**. Please include your OS, campaign, difficulty and steps to reproduce when [reporting issues](https://github.com/{release.REPO}/issues).

[Changelog](https://github.com/{release.REPO}/blob/{tag}/CHANGELOG.md)"""


def check_release(data, tag, revision, files, draft):
    expected = {p.name: 'sha256:' + release.content.digest(p) for p in files}
    assets = data['assets']
    release.require(data['tag_name'] == tag and data['target_commitish'] == revision and
                    data['draft'] is draft and (draft or data['prerelease'] is True) and
                    len(assets) == len(expected) == 4 and
                    {a['name']: a['digest'] for a in assets if a['state'] == 'uploaded'} == expected,
                    'Release state, revision or package digests differ')


def publish(tag):
    info = release.identity(tag)
    revision = info['sourceRevision']
    files = release.assemble(tag, release.ROOT / 'dist' / tag, info, prerelease=True)
    release.upload(tag, files, revision)
    repo = f'repos/{release.REPO}'
    draft = json.loads(release.output('gh', 'release', 'view', tag, '--repo', release.REPO,
                                      '--json', 'databaseId'))
    endpoint = f"{repo}/releases/{draft['databaseId']}"
    check_release(json.loads(release.output('gh', 'api', endpoint)), tag, revision, files, True)
    release.require(release.output('gh', 'api', f'{repo}/commits/{tag}', '--jq', '.sha') == revision,
                    'Tag changed before publication')
    release.output('gh', 'api', '--method', 'PATCH', endpoint, '-F', 'draft=false', '-F', 'prerelease=true',
                   '-f', 'make_latest=false', '-f', f'name=Aegean Cities {tag} — Playtest', '-f', 'body=' + notes(tag))
    public = json.loads(release.output('gh', 'api', endpoint))
    check_release(public, tag, revision, files, False)
    print(public['html_url'])


if __name__ == '__main__':
    publish(sys.argv[1])
