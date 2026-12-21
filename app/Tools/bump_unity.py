"""Finish a Commitizen bump after it has replaced Unity's bundleVersion."""
import hashlib
import json
import os
import re
import subprocess

import release

SETTINGS = 'ProjectSettings/ProjectSettings.asset'


def update_build(app, previous, tag):
    version = release.version(tag)
    path = app / SETTINGS
    manifest = app / 'content-manifest.json'
    settings = path.read_text(encoding='utf-8')
    field = f'  bundleVersion: {version}\n'
    if settings.count(field) != 1:
        raise ValueError('Commitizen did not set the expected Unity bundleVersion')

    # Only approve a version change to the previously reviewed settings.
    original = settings.replace(field, f'  bundleVersion: {previous}\n')
    digest = hashlib.sha256(original.encode()).hexdigest()
    source = manifest.read_text(encoding='utf-8')
    hashes = [member['sha256'] for record in json.loads(source)['records']
              for member in record['members'] if member['path'] == SETTINGS]
    if hashes != [digest] or source.count(digest) != 1:
        raise ValueError('Review existing Unity settings changes before bumping')

    updated, count = re.subn(r'^  buildNumber:\n    Standalone: ([1-9][0-9]*)$',
                             lambda m: f'  buildNumber:\n    Standalone: {int(m[1]) + 1}',
                             settings, flags=re.M)
    if count != 1:
        raise ValueError('Expected one standalone build number')
    path.write_bytes(updated.encode())
    manifest.write_bytes(source.replace(digest, release.content.digest(path)).encode())


if __name__ == '__main__':
    try:
        if subprocess.run(['git', 'diff', '--quiet', 'HEAD', '--', 'app/content-manifest.json'],
                          cwd=release.ROOT).returncode:
            raise ValueError('Commit the reviewed content manifest before bumping')
        update_build(release.APP, os.environ['CZ_PRE_CURRENT_VERSION'], os.environ['CZ_PRE_NEW_TAG_VERSION'])
        # Commitizen stages version_files itself. Include the derived hash in that commit.
        subprocess.run(['git', 'add', '--', 'app/content-manifest.json'], cwd=release.ROOT, check=True)
    except (KeyError, ValueError, OSError, subprocess.CalledProcessError) as error:
        raise SystemExit(f'Unity version bump failed: {error}')
