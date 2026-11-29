"""Compile the game and editor script against the requested editor's own reference assemblies."""
import subprocess
from pathlib import Path
app=Path(__file__).resolve().parents[1]
base=Path('/Applications/Unity/Hub/Editor/6000.6.10f1/Unity.app/Contents/Resources/Scripting')
mono=base/'MonoBleedingEdge/lib/mono/4.7.1-api'
flags=['-nologo','-langversion:latest','-nostdlib+','-target:library','-out:'+str(app/'Logs/AegeanCompile.dll')]
flags+=['-r:'+str(p) for p in [mono/n for n in ('mscorlib.dll','System.dll','System.Core.dll')]+[mono/'Facades/netstandard.dll']]
flags+=['-r:'+str(p) for p in (base/'Managed/UnityEngine').glob('*.dll')]
flags+=['-r:'+str(base.parents[3]/'PlaybackEngines/MacStandaloneSupport/UnityEditor.OSXStandalone.Extensions.dll')]
cmd=[str(base/'DotNetSdk/dotnet'),str(next((base/'DotNetSdk/sdk').glob('*/Roslyn/bincore/csc.dll'))),*flags,*map(str,(app/'Assets').rglob('*.cs'))]
raise SystemExit(subprocess.call(cmd))
