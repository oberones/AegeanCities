"""Fast workflow tests, independent of a Unity license or an existing build."""
import json
from pathlib import Path
import subprocess
import tempfile
import unittest
from unittest.mock import patch
import zipfile

import build
import check_content
import check_mechanics
import hashlib
import qualify


class WorkflowTests(unittest.TestCase):
    def test_commands(self):
        for windows in (True, False):
            for command in ('doctor', 'build', 'validate', 'test', 'build-windows'):
                with self.subTest(command=command, windows=windows), \
                        patch.object(build, 'WIN', windows), patch.object(build, 'doctor') as doctor, \
                        patch.object(build, 'build') as compile_players, patch.object(build, 'test') as checks, \
                        patch('sys.argv', ['build.py', command]):
                    build.main()
                    self.assertEqual(doctor.called, command != 'test')
                    self.assertEqual(checks.called, command in ('test', 'validate'))
                    if command in ('build', 'build-windows', 'validate'):
                        compile_players.assert_called_once_with(doctor.return_value, windows or command == 'build-windows')
                    else:
                        compile_players.assert_not_called()

    def test_failed_or_silent_player_cannot_reuse_report(self):
        with tempfile.TemporaryDirectory(prefix='test report ') as directory:
            report = Path(directory) / 'last report.json'
            for code in (0, 1):
                report.write_text('previous')
                def player(args, **kwargs):
                    if code:
                        Path(args[2]).write_text('failed')
                    return subprocess.CompletedProcess(args, code)
                with patch.dict('os.environ', REPORT=str(report)), patch.object(build, 'WIN', False), \
                        patch('subprocess.run', side_effect=player), patch.object(build, 'run') as compare:
                    with self.assertRaises(subprocess.CalledProcessError if code else ValueError):
                        build.test()
                    compare.assert_not_called()
                    self.assertEqual(report.read_text(), 'failed' if code else 'previous')

    def test_platform_documents(self):
        for platform, notice in check_content.NOTICES.items():
            with self.subTest(platform=platform), tempfile.TemporaryDirectory() as folder:
                dest = Path(folder)
                check_content.install_documents(build.APP, platform, dest)
                self.assertEqual({p.name for p in dest.iterdir()}, {'Player Guide.md', Path(notice).name})
                self.assertEqual((dest / 'Player Guide.md').read_bytes(), (build.ROOT / 'README.md').read_bytes())
                self.assertEqual((dest / Path(notice).name).read_bytes(), (build.APP / notice).read_bytes())
        with self.assertRaises(ValueError):
            check_content.member_name('../README.md')

    def test_unknown_zip_member(self):
        with tempfile.TemporaryDirectory() as directory:
            archive = Path(directory) / 'player.zip'
            with zipfile.ZipFile(archive, 'w') as output:
                output.writestr('unexpected.txt', b'probe')
            with self.assertRaisesRegex(ValueError, 'unexpected.txt'):
                check_content.zip_hashes(archive, {})

    def test_missing_and_wrong_editor(self):
        with tempfile.TemporaryDirectory() as directory:
            exe = Path(directory) / 'wrong' / 'Editor' / 'Unity.exe'
            with patch.dict('os.environ', UNITY=str(exe)):
                with self.assertRaisesRegex(ValueError, 'Install Unity'):
                    build.doctor(True)
                exe.parent.mkdir(parents=True)
                exe.touch()
                with self.assertRaisesRegex(ValueError, 'pinned Unity'):
                    build.doctor(True)

    def test_report_corruption(self):
        # Synthetic input keeps the comparator unit test independent of local Unity outputs.
        sheet = build.APP / 'mechanics.json'
        catalogue = build.read(build.APP / 'Assets/Resources/Starts.json')
        targets = build.read(sheet)
        digest = hashlib.sha256(sheet.read_bytes()).hexdigest()
        inventory = dict(flavor='checks', platform='macos', buildId='fixture', sheetSha256=digest)
        steps = [
            'Regional orders in both views',
            'Mycenaean campaign entry',
            'Grand campaign maps',
            'found tutorial',
            'found kallipolis',
            'found open-play',
            'load backup from the title',
            'TestPresentationAssets',
            'Standalone balance on VeryEasy',
            'Standalone balance on Easy',
            'Standalone balance on Normal',
            'Standalone balance on Hard',
            'Standalone balance on Impossible',
            'Alternative treaties',
            'Chapter views',
            'standalone save protection',
            'tutorial disconnected plot and inspected road repair',
            'tutorial household arrival',
            'tutorial actual food delivery',
            'tutorial restart and mode isolation',
            'Kallipolis service and occupied expansion',
            'Open play neighborhoods and food',
            'Fourteen sanctuaries',
            'Atlantis named saves',
            'Atlantis on VeryEasy',
            'Atlantis on Easy',
            'Atlantis on Normal',
            'Atlantis on Hard',
            'Atlantis on Impossible',
            'Road to Troy on VeryEasy',
            'Road to Troy on Easy',
            'Road to Troy on Normal',
            'Road to Troy on Hard',
            'Road to Troy on Impossible',
            'save and quit, relaunch and continue',
            'competing campaign Continue',
            'interrupted and repeated episode transition',
            'Standalone views and inspection',
            'Workshop models and footprints',
            'TestSimulationRateAcrossRenderTargets',
            'Standalone balance comparison',
        ]
        data = dict(version=targets['version'], ruleset=targets['ruleset'], platform='macos',
                    buildId='fixture', sheetSha256=digest,
                    steps=[dict(step=name, passed=True) for name in steps],
                    measurements=[dict(row, observed=row['value']) for row in targets['values']])

        def compare(data):
            return check_mechanics.check(data, targets, digest, inventory, catalogue)

        self.assertGreater(compare(data), 0)
        data['measurements'][0]['observed'] += 1
        with self.assertRaisesRegex(ValueError, 'expected'):
            compare(data)
        data['measurements'] = []
        with self.assertRaisesRegex(ValueError, 'missing observations'):
            compare(data)
        data['buildId'] = 'wrong'
        with self.assertRaisesRegex(ValueError, 'identity'):
            compare(data)

    def test_incomplete_qualification(self):
        with tempfile.TemporaryDirectory() as temp, patch.dict('os.environ', AEGEAN_REVIEW=temp), \
                patch.object(qualify, 'identity', return_value={}), patch.object(qualify, 'probes', return_value=[]), \
                patch.object(qualify, 'review_items', return_value=['Sound']):
            (Path(temp) / 'candidate.json').write_text(json.dumps(dict(identity={}, probes=[])))
            (Path(temp) / 'reviews.json').write_text('{"Sound":{"status":"pending"}}')
            with self.assertRaisesRegex(ValueError, 'Incomplete review'):
                qualify.qualify()


if __name__ == '__main__':
    unittest.main()
