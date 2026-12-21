"""Exercise release policy with local fixtures and a mocked GitHub CLI."""
import hashlib
import json
from pathlib import Path
import tempfile
import unittest
from unittest.mock import patch
import zipfile

import bump_unity
import release


class ReleaseTests(unittest.TestCase):
    def setUp(self):
        temp = tempfile.TemporaryDirectory()
        self.addCleanup(temp.cleanup)
        self.folder = Path(temp.name)
        self.info = dict(version='1.2.3', buildNumber=1, sourceRevision='a' * 40, manifestSha256='b' * 64)
        self.tag = 'v1.2.3'
        for platform in release.TARGETS:
            name = release.filename(self.tag, platform)
            path = self.folder / name
            path.write_bytes(platform.encode())
            record = dict(self.info, platform=platform, file=name, bytes=path.stat().st_size,
                          sha256=release.content.digest(path), buildId='1' * 32, checksId='2' * 32,
                          distributionSigned=False)
            release.content.write_json(self.folder / (platform + '.json'), record)

    def test_stable_version_only(self):
        self.assertEqual(release.version('v12.30.0'), '12.30.0')
        for tag in ('main', 'v1', 'v1.0', '1.0.0', 'v1.2.3-rc1', 'v01.2.3', 'v1.0.0/../x', 'v1.0.0\n'):
            with self.subTest(tag=tag), self.assertRaises(ValueError):
                release.version(tag)

    def test_version_must_match_settings(self):
        with self.assertRaisesRegex(ValueError, 'Unity version'):
            release.identity('v123456.789.999')

    def test_commitizen_version_matches_unity(self):
        config = (release.ROOT / '.cz.toml').read_text(encoding='utf-8')
        version, = [line.split('"')[1] for line in config.splitlines() if line.startswith('version = ')]
        self.assertEqual(release.identity('v' + version)['version'], version)

    def test_unity_bump_only_reviews_version_and_build(self):
        path = self.folder / bump_unity.SETTINGS
        path.parent.mkdir()
        original = '  bundleVersion: 1.2.2\n  buildNumber:\n    Standalone: 9\n  switchDisplayVersion: 1.2.2\n'
        member = dict(path=bump_unity.SETTINGS, sha256=hashlib.sha256(original.encode()).hexdigest())
        manifest = self.folder / 'content-manifest.json'
        manifest.write_bytes(json.dumps(dict(records=[dict(members=[member])])).encode())
        bumped = original.replace('1.2.2', '1.2.3', 1)
        path.write_bytes((bumped + '  other: changed\n').encode())
        with self.assertRaisesRegex(ValueError, 'Review existing'):
            bump_unity.update_build(self.folder, '1.2.2', self.tag)
        path.write_bytes(bumped.encode())
        bump_unity.update_build(self.folder, '1.2.2', self.tag)
        self.assertEqual(path.read_text(), bumped.replace('Standalone: 9', 'Standalone: 10'))
        self.assertEqual(json.loads(manifest.read_bytes())['records'][0]['members'][0]['sha256'],
                         release.content.digest(path))

    def test_only_two_packages_and_public_metadata(self):
        (self.folder / 'checks.zip').write_bytes(b'never ship')
        files = release.assemble(self.tag, self.folder, self.info)
        self.assertEqual([p.name for p in files], ['Aegean-Cities-1.2.3-macOS-Universal.dmg',
                         'Aegean-Cities-1.2.3-Windows-x64.zip', 'release.json', 'SHA256SUMS'])
        self.assertEqual(files[-1].read_text().splitlines(),
                         [release.content.digest(p) + '  ' + p.name for p in files[:-1]])

    def test_reject_wrong_release_identity(self):
        for key, value in [('platform', 'macos'), ('file', '../test'), ('sourceRevision', 'c' * 40),
                           ('manifestSha256', 'd' * 64), ('checksId', '1' * 32), ('version', '2.0.0'),
                           ('distributionSigned', True)]:
            with self.subTest(key=key), self.assertRaises(ValueError):
                path = self.folder / 'windows.json'
                original = release.build.read(path)
                release.content.write_json(path, {**original, key: value})
                try:
                    release.assets(self.tag, self.folder, self.info)
                finally:
                    release.content.write_json(path, original)

    def test_reject_missing_or_changed_bytes(self):
        p = self.folder / release.filename(self.tag, 'macos')
        p.write_bytes(b'xxxxx')
        with self.assertRaisesRegex(ValueError, 'Invalid package'):
            release.assets(self.tag, self.folder, self.info)
        p.unlink()
        with self.assertRaises(ValueError):
            release.assets(self.tag, self.folder, self.info)

    def test_renamed_windows_archive(self):
        path = self.folder / 'renamed.zip'
        with zipfile.ZipFile(path, 'w') as z:
            z.writestr('Aegean Cities.exe', b'fixture')
        inv = dict(artifactSha256=release.content.digest(path), memberCount=1,
                   members={'Aegean Cities.exe': {'sha256': hashlib.sha256(b'fixture').hexdigest()}})
        release.windows_zip(path, inv, False)
        with zipfile.ZipFile(path, 'a') as z:
            z.writestr('extra', b'extra')
        with self.assertRaisesRegex(ValueError, 'ZIP changed'):
            release.windows_zip(path, inv, False)

    def test_no_upload_to_public_release_or_moved_tag(self):
        revision = self.info['sourceRevision']
        for remote, draft in [('wrong', True), (revision, False)]:
            answers = [json.dumps(dict(sha=remote)), json.dumps([[dict(tag_name=self.tag, draft=draft)]])]
            with patch.object(release, 'output', side_effect=answers), patch('subprocess.run') as run:
                with self.assertRaises(ValueError):
                    release.upload(self.tag, [], revision)
                run.assert_not_called()

    def test_resume_matching_draft_without_clobber(self):
        revision = self.info['sourceRevision']
        files = release.assemble(self.tag, self.folder, self.info)
        assets = [dict(name=p.name, digest='sha256:' + release.content.digest(p)) for p in files]
        draft = dict(id=3, tag_name=self.tag, target_commitish=revision, draft=True, assets=assets[:-1])
        answers = [dict(sha=revision), [[draft]], dict(draft=True, assets=assets)]
        with patch.object(release, 'output', side_effect=map(json.dumps, answers)), patch('subprocess.run') as run:
            release.upload(self.tag, files, revision)
            run.assert_called_once_with(['gh', 'release', 'upload', self.tag, files[-1], '--repo', release.REPO],
                                        check=True)


class SigningTests(unittest.TestCase):
    def test_only_allowed_binary_changes(self):
        exe = 'Aegean Cities.exe'
        inv = dict(members={exe: dict(sha256='old'), 'Credits.md': dict(sha256='original')})
        members = {exe: 'new', 'Credits.md': 'original'}
        compare = release.signing.signed_members
        self.assertEqual(compare('windows', inv, members), {exe: 'new'})
        for bad in [{**members, exe: 'old'}, {**members, 'Credits.md': 'tamper'}, {exe: 'new'},
                    {**members, 'payload': 'extra'}]:
            with self.subTest(bad=bad), self.assertRaises(ValueError):
                compare('windows', inv, bad)

    def test_no_credential_fallback(self):
        with patch.dict('os.environ', {}, clear=True), patch('subprocess.run') as run:
            with self.assertRaisesRegex(ValueError, 'AEGEAN_DEVELOPER_ID'):
                release.signing.sign_mac(Path('Game.app'))
            with self.assertRaisesRegex(ValueError, 'AEGEAN_CERT_THUMBPRINT'):
                release.signing.sign_windows(Path('Game.exe'))
            run.assert_not_called()

    def test_notarization_rejection_never_staples(self):
        settings = dict(AEGEAN_DEVELOPER_ID='Developer ID Application: Test (ABC1234567)',
                        AEGEAN_NOTARY_PROFILE='test')
        with patch.dict('os.environ', settings), patch('builtins.print'), patch('subprocess.run') as run, \
                patch('subprocess.check_output', return_value=b'{"id":"test","status":"Invalid"}'):
            with self.assertRaisesRegex(ValueError, 'did not accept'):
                release.signing.notarize(Path('game.dmg'))
            self.assertEqual(run.call_count, 1)
            self.assertEqual(run.call_args.args[0][0], 'codesign')

    def test_mac_library_change_allowed_but_not_other_data(self):
        binary = 'Contents/MacOS/Aegean Cities'
        framework = 'Contents/Frameworks/UnityPlayer.dylib'
        data = 'Contents/Resources/Data/resources.assets'
        inv = dict(members={p: dict(sha256='old') for p in [binary, framework, data]})
        actual = {binary: 'signed', framework: 'signed', data: 'old'}
        changed = release.signing.signed_members('macos', inv, actual)
        self.assertEqual(set(changed), {binary, framework})
        with self.assertRaises(ValueError):
            release.signing.signed_members('macos', inv, {**actual, data: 'changed'})


class PlatformTests(unittest.TestCase):
    def test_windows_architecture(self):
        with tempfile.TemporaryDirectory() as tmp:
            exe = Path(tmp) / 'fixture.exe'
            header = b'MZ' + bytes(58) + (64).to_bytes(4, 'little') + b'PE\0\0'
            exe.write_bytes(header + b'\x64\x86')
            release.check_windows_architecture(exe)
            for invalid in (b'', b'MZ', header + b'\x4c\x01'):
                exe.write_bytes(invalid)
                with self.assertRaises(ValueError):
                    release.check_windows_architecture(exe)
