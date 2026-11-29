"""Rebuild the original character assets using Python 3, without the game disc."""
import json
from pathlib import Path
from cast import roster
from sculpt import model
from mesh import save_glb
from motion import make_clips

dest=Path(__file__).resolve().parents[2]/'Assets/Resources/Characters'
dest.mkdir(exist_ok=True,parents=True)
entries=[]
for f in roster():
    m=model(f)
    clips=list(make_clips(f,m))
    save_glb(dest/(f.id+'.glb'),f,m,clips)
    entries.append(dict(id=f.id,name=f.name,group=f.group,action=f.act,sites=f.sites.split(),
                        clips=[c[0] for c in clips]))
(dest/'Cast.json').write_text(json.dumps(dict(figures=entries),ensure_ascii=False,indent=2)+'\n')
print(len(entries),'rigged characters,',sum(len(c['clips']) for c in entries),'animation clips')
