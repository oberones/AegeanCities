"""Compare a native check report with the same player build and balance targets."""
import argparse
import hashlib
import json
from pathlib import Path


def check(report, sheet, sheet_hash, inventory, catalogue):
    def require(valid, reason):
        if not valid:
            raise ValueError(reason)

    require(report['version'] == sheet['version'] == 2 and report['ruleset'] == sheet['ruleset'],
            'wrong mechanics version or ruleset')
    require(inventory['flavor'] == 'checks' and inventory['platform'] == report['platform'] and
            inventory['buildId'].lower() == report['buildId'].lower() and
            inventory['sheetSha256'] == report['sheetSha256'] == sheet_hash, 'mismatched build or target sheet identity')
    steps = report['steps']
    require(steps and all(s.get('passed') is True and s.get('step') for s in steps),
            'failed or incomplete player steps: ' + ', '.join(s.get('step','unnamed') for s in steps if s.get('passed') is not True))
    required_steps = {'Mycenaean campaign entry', 'six episode openings', 'Five Cups meal and port',
                      'load backup from the title', 'episode opening and delivery', 'TestPresentationAssets',
                      'standalone save protection', 'save and quit, relaunch and continue',
                      'TestSimulationRateAcrossRenderTargets', 'Standalone balance comparison'}
    required_steps.update({'competing campaign Continue','interrupted and repeated episode transition'})
    required_steps.update('inheritance '+relief+' and '+cart for relief in ('grain','tools') for cart in ('seed','millstones'))
    required_steps.update({'turning tide and civilian meals','two winter neighborhoods','six campaign maps and landmarks'})
    required_steps.update({'Hera’s feast and service lamps','Poseidon and both creature routes',
                           'paused historical notes and ending archive'})
    scopes = ('VeryEasy','Easy','Normal','Hard','Impossible')
    required_steps.add("coincident warning and strict fire cutoff")
    required_steps.update("six episodes on "+level for level in scopes if level!="Normal")
    required_steps.update('Standalone balance on ' + scope for scope in scopes)
    required_steps.update('found ' + start['id'] for start in catalogue['starts'] if start['mode'] != 'campaign')
    required_steps.add('Standalone views and inspection')
    if catalogue['stage'] == 'ga':
        required_steps.update({
            'tutorial disconnected plot and inspected road repair',
            'tutorial household arrival', 'tutorial actual food delivery', 'tutorial restart and mode isolation',
            'Kallipolis service and occupied expansion', 'Open play neighborhoods and food',
        })
    require(len(steps) == len({step['step'] for step in steps}), 'duplicate player step')
    missing = required_steps - {step['step'] for step in steps}
    require(not missing, 'missing player steps: ' + ', '.join(sorted(missing)))
    key = lambda sample: (sample['group'],sample['scope'],sample['name'])
    targets = {key(row): row for row in sheet['values']}
    require(len(targets) == len(sheet['values']), 'duplicate target')
    for scope in scopes:
        require({k[0] for k in targets if k[1] == scope} >=
                {'housing','workforce','production','trade','hazards','defense','voyage','warning','rescue','evacuation','carriers','winter'}, 'incomplete target scope ' + scope)
    seen = set()
    for sample in report['measurements']:
        k = key(sample)
        require(k not in seen, f'duplicate observation {k}')
        require(k in targets, f'unknown observation or scope {k}')
        expected = targets[k]
        require(type(sample['observed']) is int and sample['observed'] == expected['value'] and
                sample['unit'] == expected['unit'], f'{k}: expected {expected["value"]} {expected["unit"]}, got {sample["observed"]} {sample["unit"]}')
        seen.add(k)
    require(seen == targets.keys(), f'missing observations: {sorted(targets.keys() - seen)}')
    return len(seen)


def main():
    root = Path(__file__).resolve().parents[1]
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('report',type=Path)
    parser.add_argument('--inventory',type=Path,help='matching final checks package inventory')
    args = parser.parse_args()
    try:
        report = json.loads(args.report.read_text(encoding='utf-8-sig'))
        if report['platform'] not in ('macos','windows'):
            raise ValueError('unrecognized player platform')
        path = args.inventory or root/'Logs/standalone/packages'/f'{report["platform"]}-checks'/'inventory.json'
        sheet = (root/'mechanics.json').read_bytes()
        catalogue = json.loads((root/'Assets/Resources/Starts.json').read_text(encoding='utf-8-sig'))
        count = check(report,json.loads(sheet),hashlib.sha256(sheet).hexdigest(),
                      json.loads(path.read_text(encoding='utf-8-sig')),catalogue)
    except (ValueError, KeyError, TypeError, OSError) as error:
        parser.exit(1,f'Mechanics comparison failed: {error}\n')
    print(f'{count} observations matched the {report["platform"]} check build {report["buildId"]}.')


if __name__ == '__main__':
    main()
