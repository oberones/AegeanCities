"""Regenerate the project-authored character geometry and motion, or check the exports."""
import argparse
import json
import tempfile
from pathlib import Path
from cast import roster
from sculpt import model
from mesh import save_glb
from motion import make_clips


def generate(dest):
    entries = []
    for figure in roster():
        mesh = model(figure)
        clips = list(make_clips(figure, mesh))
        save_glb(dest / (figure.id + '.glb'), figure, mesh, clips)
        entries.append(dict(id=figure.id, name=figure.name, group=figure.group, action=figure.act,
                            sites=figure.sites.split(), clips=[c[0] for c in clips]))
    (dest / 'Cast.json').write_text(json.dumps(dict(figures=entries), ensure_ascii=False, indent=2)+'\n')
    return entries


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--check', action='store_true', help='regenerate in a temporary folder and compare every export')
    args = parser.parse_args()
    resources = Path(__file__).resolve().parents[2] / 'Assets/Resources/Characters'
    resources.mkdir(exist_ok=True, parents=True)
    with tempfile.TemporaryDirectory() as temporary:
        dest = Path(temporary) if args.check else resources
        entries = generate(dest)
        required = {e['id']+'.glb' for e in entries} | {'Cast.json'}
        actual = {path.name for path in resources.iterdir() if path.is_file() and path.suffix != '.meta' and not path.name.startswith('.')}
        for name in sorted(actual ^ required):
            parser.exit(1, 'Unresolved character export: '+name+'\n')
        if args.check:
            for name in sorted(required):
                if (resources/name).read_bytes() != (dest/name).read_bytes():
                    parser.exit(1, 'Character export differs from source: '+name+'\n')
    print(len(entries), 'characters and', sum(len(e['clips']) for e in entries), 'animation clips')
