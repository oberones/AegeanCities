"""Prepare an isolated native candidate and bind manual reviews to its evidence."""
import os
from pathlib import Path
import shutil
import sys
import tempfile
import zipfile

import check_content as content
from build import APP, ROOT, HOST, WIN, ARCHIVES, editor_path, read, run


def snapshot():
    # Use a separate project so an active working Library is never removed or reused.
    content.validate(APP)
    base = ROOT / '.qualification'
    base.mkdir(exist_ok=True)
    candidate = Path(tempfile.mkdtemp(prefix=HOST + '-', dir=base))
    print(f'Qualification directory: {candidate}', flush=True)
    project = candidate / 'app'
    for folder in ('Assets', 'ProjectSettings', 'Packages'):
        shutil.copytree(APP / folder, project / folder)
    manifest = APP / 'content-manifest.json'
    shutil.copyfile(manifest, project / manifest.name)
    for record in read(manifest)['records']:
        for item in record['members']:
            path = project / item['path']
            if not path.exists():
                path.parent.mkdir(parents=True, exist_ok=True)
                shutil.copy2(APP / item['path'], path)
    content.validate(project)
    return candidate


def expect_rejection(action, name):
    try:
        action()
    except ValueError as error:
        if name in str(error):
            print(f'Expected rejection: {error}')
            return str(error)
        raise
    raise ValueError(f'Accepted invalid input: {name}')


def probes(project):
    landscape = 'Assets/Resources/Landscapes/Mycenae.json'
    with tempfile.TemporaryDirectory(dir=project.parent) as temp:
        copy = Path(temp) / 'app'
        shutil.copytree(project, copy, ignore=shutil.ignore_patterns('Library', 'Logs', 'Release', 'Build', 'Temp'))
        (copy / landscape).unlink()
        results = [expect_rejection(lambda: content.validate(copy), landscape)]
        shutil.copyfile(project / landscape, copy / landscape)
        manifest = copy / 'content-manifest.json'
        data = read(manifest)
        for record in data['records']:
            record['members'] = [m for m in record['members'] if m['path'] != landscape]
        content.write_json(manifest, data)
        results.append(expect_rejection(lambda: content.validate(copy), landscape))
        if WIN:
            name = 'unreviewed-content-probe.txt'
            archive = Path(temp) / 'probe.zip'
            shutil.copyfile(project / 'Release' / ARCHIVES['release'].name, archive)
            with zipfile.ZipFile(archive, 'a') as out:
                out.writestr(name, b'probe')
            receipt = project / 'Logs/standalone/packages/windows-release/expected.json'
            results.append(expect_rejection(lambda: content.reconcile(project, receipt, archive), name))
        return results


def identity(project):
    content.validate(project)
    report = project / 'Logs/self-test.json'
    packages = {}
    for flavor, folder in [('release', 'Release'), ('checks', 'Build')]:
        directory = project / 'Logs/standalone/packages' / f'{HOST}-{flavor}'
        artifact = project / folder / (ARCHIVES[flavor].name if WIN else
                                       ('Game.app' if flavor == 'checks' else 'Aegean Cities.app'))
        content.reconcile(project, directory / 'expected.json', artifact)
        inventory = read(directory / 'inventory.json')
        packages[flavor] = {key: inventory[key] for key in ('buildId', 'sourceRevision', 'artifactSha256', 'manifestSha256')}
    run(sys.executable, APP / 'Tools/check_mechanics.py', report, '--inventory',
        project / 'Logs/standalone/packages' / f'{HOST}-checks/inventory.json')
    return dict(platform=HOST, packages=packages, report=content.digest(report))


def review_items(project):
    starts = read(project / 'Assets/Resources/Starts.json')['starts']
    return (['Play, save and resume ' + start['title'] for start in starts] +
            ['Campaign branches, retry and ending', 'Backup recovery and private slot isolation',
             'Audio and controls', 'Presentation at all four resolutions'])


def qualify():
    existing = os.getenv('AEGEAN_REVIEW')
    if existing:
        candidate = Path(existing).resolve()
        project = candidate / 'app'
        record = read(candidate / 'candidate.json')
        if record['identity'] != identity(project) or record['probes'] != probes(project):
            raise ValueError('Candidate changed. Qualify a new build.')
        reviews = read(candidate / 'reviews.json')
        for name in review_items(project):
            row = reviews[name]
            if row['status'] != 'passed' or not row['evidence'].strip():
                raise ValueError(f'Incomplete review: {name}')
            evidence = (candidate / row['evidence']).resolve()
            if not evidence.is_relative_to(candidate) or not evidence.is_file() or not evidence.stat().st_size:
                raise ValueError(f'Missing review evidence for {name}')
        print(f'{HOST} qualification passed for {candidate}')
        return 0
    candidate = snapshot()
    project = candidate / 'app'
    run(sys.executable, project / 'Tools/build.py', 'play-check', env=dict(os.environ, UNITY=str(editor_path())))
    run(sys.executable, project / 'Tools/build.py', 'validate',
        env=dict(os.environ, REPORT=str(project / 'Logs/self-test.json'), UNITY=str(editor_path())))
    if not WIN:
        # Some Apple toolchains parse a second architecture as another input.
        for arch in ('arm64', 'x86_64'):
            run('lipo', project / 'Release/Aegean Cities.app/Contents/MacOS/Aegean Cities', '-verify_arch', arch)
    content.write_json(candidate / 'candidate.json', dict(identity=identity(project), probes=probes(project)))
    content.write_json(candidate / 'reviews.json', {key: dict(status='pending', evidence='') for key in review_items(project)})
    print(f'Automated checks passed. Manual reviews pending in {candidate}')
    return 2
