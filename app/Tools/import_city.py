"""Convert privately owned map, animation and font data into compact Unity resources."""
import collections
import json
import os
import re
import shutil
import struct
import sys
from pathlib import Path

app = Path(__file__).resolve().parents[1]
sys.path.insert(0, str(app/'Tools/formats-reference/tools'))
import pakfile, sg3, scenario_reader, tutorial_reader

disc = Path(os.environ.get('AEGEAN_DISC', '/Users/oberon/Downloads/zeus')).resolve()
cab = app/'Tools/disc/Executable'
res = app/'Assets/Resources'
credits = {}
def used(path, role):
    if path.is_relative_to(cab):
        key = 'data1.cab / Executable/' + path.relative_to(cab).as_posix()
    else:
        key = path.relative_to(disc).as_posix()
    credits[key] = role
def write_json(name, data):
    (res/(name+'.json')).write_text(json.dumps(data, separators=(',',':')))
def copy(path, folder, name=None):
    directory = res/folder
    directory.mkdir(exist_ok=True, parents=True)
    shutil.copyfile(path,directory/(name or path.name))

# Column positions are described in the original model file, above the records.
buildings = [
('road','Road','ROAD',1,1,0,'Link homes and workplaces. Drag across the land to pave a route.'),
('house','Common housing','HOUSE1_HUT',2,2,0,'Families arrive by road. Food, water and culture help their homes grow.'),
('well','Fountain','FOUNTAIN',2,2,0,'Water bearers walk nearby streets and supply the homes they pass.'),
('maintenance','Maintenance office','SUPER_OFFICE',2,2,0,'Superintendents patrol the roads and reduce fire and collapse risks.'),
('block','Roadblock','NO_ACCESS',1,1,0,'Place on a road to turn roaming service workers back.'),
('avenue','Avenue','AVENUE',1,1,0,'A paved, landscaped road that improves its surroundings.'),
('garden','Gardens','GARDENS',1,1,0,'Raise the appeal of nearby housing with a planted courtyard.'),
('clear','Clear land','DIG',1,1,0,'Remove a building, tree or road. The treasury pays per cleared site.'),
('wheat','Wheat farm','WHEAT_FARM',3,3,1,'Sow in fertile meadow. The wheat harvest goes to a connected granary.'),
('onion','Onion farm','ONION_FARM',3,3,1,'Raise onions on a meadow for the city’s food stores.'),
('carrot','Carrot farm','CARROT_FARM',3,3,1,'Grow carrots on fertile meadow for the food vendors.'),
('granary','Granary','GRANARY',3,3,1,'Store harvests for your city. Producers and markets need a shared road.'),
('market','Common agora','AGORA_SMALL',3,3,1,'Install vendors here to distribute food, fleece and olive oil to homes.'),
('fish','Fishing wharf','FISHING_WHARF',2,2,1,'Build beside water to land fresh fish for the granary.'),
('sheep','Carding shed','SHEEP_FARM',2,2,1,'Gather fleece from nearby sheep pastures.'),
('pasture','Sheep pasture','SHEEP',1,1,1,'Graze sheep on meadow within reach of a carding shed.'),
('olive','Olive grove','OLIVE_TREE',1,1,2,'Plant olive trees for growers to harvest.'),
('grower','Growers’ lodge','GROWERS_LODGE',2,2,2,'Gather olives from surrounding groves.'),
('press','Olive press','OIL_PRESS',2,2,2,'Press stored olives into oil for export or your agora.'),
('store','Storehouse','STOREHOUSE',3,3,2,'Holds fleece, olives, oil and materials for workshops and traders.'),
('trade','Trading post','TRADING_POST',3,3,2,'Buy and sell goods through the trade ledger. Needs road access.'),
('tax','Tax office','TAX_OFFICE',2,2,2,'Collect a portion of household income for the treasury.'),
('timber','Timber mill','TIMBER_MILL',2,2,2,'Cut timber near a stand of trees. Supply a storehouse by road.'),
('quarry','Marble quarry','MARBLE_QUARRY',2,2,2,'Quarry stone beside rocky terrain and store the marble.'),
('college','College','COLLEGE',3,3,3,'Train philosophers who walk to a podium and bring culture to homes.'),
('podium','Podium','PODIUM',2,2,3,'Give philosophers from the college a destination on the road.'),
('healer','Infirmary','INFIRMARY',2,2,3,'Send healers through the neighborhood.'),
('temple','Sanctuary of Demeter','LARGE_SANC_DEMETER',6,5,3,'Employ priests and pray for food when the sanctuary is staffed.'),
('palace','Palace','PALACE',5,5,3,'The seat of government. Protect it when an army approaches.'),
('guard','Watchpost','GUARDPOST',2,2,4,'Watchmen patrol the neighborhood and protect its people.'),
('wall','City wall','WALL',1,1,4,'Place stone defenses in the path of invaders.'),
('tower','Defense tower','TOWER',2,2,4,'Staff the tower to defend nearby streets during a raid.'),
('armor','Armory','ARMORY',2,2,4,'Use bronze to produce armor for the city’s defenders.'),
('bronze','Foundry','FOUNDRY',2,2,4,'Produce bronze near rock and send it to the storehouse.'),
]
buildings += [
('bridge','Bridge','LARGE_BRIDGE',1,1,0,'Carry a road over water. Start at a shore and extend it across the channel.'),
('elite','Elite housing','ELITE_VACANT',4,4,0,'House aristocrats in an attractive neighborhood with food, oil, fleece and culture.'),
('dairy','Dairy','GOAT_FARM',2,2,1,'Collect cheese from a nearby goat pasture.'),
('goat','Goat pasture','GOAT',1,1,1,'Graze goats within reach of a dairy.'),
('hunt','Hunting lodge','HUNTING_LODGE',2,2,1,'Bring game from nearby woodland to the granary.'),
('urchin','Urchin quay','URCHIN_COLLECTOR',2,2,1,'Collect sea urchins from the shoreline.'),
('grape','Grapevines','GRAPEVINE',1,1,2,'Grow grapes near a growers’ lodge.'),
('wine','Winery','WINERY',2,2,2,'Turn grapes into wine.'),
('sculpture','Sculpture studio','SCULPTURE_STUDIO',3,3,2,'Craft bronze sculpture for sanctuaries and trade.'),
('mint','Mint','MINT',2,2,2,'Employ miners near rock to raise revenue.'),
('theatre','Theater','THEATRE',4,4,3,'A cultural destination for actors from a drama school.'),
('drama','Drama school','DRAMA_SCHOOL',2,2,3,'Train actors to walk to the theater.'),
('stadium','Stadium','STADIUM',5,4,3,'Hold athletic contests with a connected gymnasium.'),
('gym','Gymnasium','GYMNASIUM',3,3,3,'Train athletes for the stadium.'),
('hall','Hero’s hall','HEROES_HALL',4,4,4,'Prepare a hall and petition a hero to undertake an expedition.'),
('ranch','Horse ranch','HORSE_RANCH',3,3,4,'Feed horses from city stores and train mounted defenders.'),
('wharf','Trireme wharf','WARSHIP_WHARF',3,3,4,'A coastal military harbor requiring a full crew.')]
for i,god in enumerate(['Zeus','Poseidon','Demeter','Apollo','Artemis','Ares','Aphrodite','Hermes','Athena','Hephaestus','Dionysus','Hades']):
    if i!=2:buildings.append(('god'+str(i),'Sanctuary of '+god,'LARGE_SANC_'+god.upper(),6,5,3,'House the city’s patron and petition for divine aid.'))
# The original plans specify relative tile positions, component IDs and elevations.
plans = {}
for key,label,token,w,h,group,desc in buildings:
    if key == 'palace' or key == 'temple' or key.startswith('god'):
        name = 'palace.txt' if key == 'palace' else 'Sanctuary_' + token[11:].replace('HEPHAESTUS', 'HEPHAISTOS') + '.txt'
        path = cab/'Model'/name
        rows = [tuple(map(int, match)) for match in re.findall(r'\{\s*(-?\d+)\s*,\s*(-?\d+)\s*,\s*(\d+)\s*,\s*(\d+)\s*,?\s*\}', path.read_text(encoding='cp1252'))]
        xmin, zmin = min(t[0] for t in rows), min(t[1] for t in rows)
        plans[key] = dict(key=key, source=name, w=1+max(t[0] for t in rows)-xmin, h=1+max(t[1] for t in rows)-zmin,
                          tiles=[dict(x=x-xmin, z=z-zmin, type=t, lift=e) for x,z,t,e in rows])
        used(path,'Original monument layout and tile dimensions')
write_json('MonumentPlans',dict(items=list(plans.values())))
rules=[]; houses=[]
for d in ['VeryEasy','Easy','Normal','Hard','Impossible']:
    p=cab/f'Model/Zeus_Model_{d}.txt'
    used(p,'Converted building and housing rules')
    body=p.read_text(encoding='cp1252')
    def ints(line): return [int(x) for x in re.findall(r'-?\d+',line.split('{',1)[1].split('}')[0].split(',,')[0])]
    for key,label,token,w,h,group,desc in buildings:
        line=next(l for l in body.splitlines() if f',BUILD_{token},' in l)
        v=ints(line)
        if key in plans: w,h=plans[key]['w'],plans[key]['h']
        rules.append(dict(key=key,label=label,token=token,difficulty=d,w=w,h=h,group=group,desc=desc,cost=v[0],appeal=v[1],step=v[2],change=v[3],reach=v[4],jobs=v[5],fire=v[6],damage=v[7]))
    for l in body.split('ALL HOUSES')[-1].splitlines():
        if re.match(r'^(\d:|Elite [1-4]:)',l):
            v=ints(l)
            houses.append(dict(difficulty=d,label=l.split(': ')[1].split(',')[0],capacity=v[17],low=v[0],high=v[1],culture=v[2],water=v[3],food=v[8],fleece=v[9],oil=v[10],wine=v[11],armor=v[12],horses=v[7],education=v[4],soldiers=v[5],tax=v[18]))
forces=[]
for level,suffix in [('VeryEasy','veryeasy'),('Easy','easy'),('Normal','normal'),('Hard','hard'),('Impossible','impossible')]:
    p=cab/('Model/Figure_model_'+suffix+'.txt')
    used(p,'Soldier and walker ratings by difficulty')
    for l in p.read_text(encoding='cp1252').splitlines():
        if '{,' not in l:continue
        cols=l.split(',');name=cols[1] if len(cols)>2 else ''
        if name not in ('Rabble','Hoplite','Horseman','Non Player Greek Hoplite','Non Player Greek Rabble','Water Bearer','Actor','Peddler','Immigrant'):continue
        v=[int(n) for n in re.findall(r'-?\d+',l.split('{')[1].split('}')[0])]
        forces.append(dict(difficulty=level,label=name,hp=v[1],attack=v[2],armor=v[3],missileArmor=v[4],missile=v[5],range=v[6],rate=v[7],speed=v[8]))
write_json('CityRules',dict(buildings=rules,houses=houses,figures=forces))
# Terrain flags are kept losslessly; original elevation uses a separate byte plane.
scenarios=[]; maps=[]; (res/'Maps').mkdir(exist_ok=True)
for p in sorted((cab/'Adventures').glob('*.pak')):
    archive=pakfile.PakFile(p)
    scenarios.extend(scenario_reader.extract(p,archive,len(maps),cab))
    count=struct.unpack_from('<I',archive.data,8)[0]
    titles=[]
    for i in range(count):
        field=archive.header.values['episode_texts'][356*i:356*(i+1)]
        title=field[93:].split(b'\0')[0].decode('cp1252','replace')
        titles.append(title)
    for i,m in enumerate(archive.maps):
        idx=len(maps)
        out=res/f'Maps/map{idx}.bytes'
        out.write_bytes(m.chunks[6].data+m.chunks[23].data)
        maps.append(dict(id=idx,adventure=p.stem.lstrip('[#&@]^{}'),colony=i,episodes=count,titles=titles,kind=archive.header.values['kind'][0]))
    used(p,'Terrain and elevation converted from all embedded maps')
tutorialOrder=['housing','food','agora','culture','hygiene','goods','oliveoil','firstcity','interface','trade','palace','warrior','sanctuary','colony','peacewar','bigcity']
for idx,name in enumerate(tutorialOrder):
    path=cab/f'Adventures/tutorial{idx:02}.sav'
    item=next(m for m in maps if m['adventure']==name and m['colony']==0)
    write_json('Maps/tutorial'+str(item['id']),tutorial_reader.read(path,buildings))
    used(path,'Converted tutorial roads, populated plots, treasury and date')
write_json('Maps/index',dict(maps=maps))
write_json('Scenarios',dict(items=scenarios))
used(cab/'Zeus_MM.eng','Short episode titles')
used(cab/'Zeus_Text.eng','Names of neighboring cities and evidence for patron blessings and hero roles')
used(cab/'Zeus.exe','Static research into model tables, sanctuary plans and city diagnostics')
used(cab/'Model/Tax_Sentiment_Model.txt','Tax rate and sentiment settings')
# Assemble original walking cycles in a uniform cell around the shared foot anchor.
s=sg3.SgFile(cab/'DATA/SprMain.sg3')
for fn in ['SprMain.sg3','SprMain.555','Zeus_Fonts.sg3','zeus_Fonts.555']: used(cab/'DATA'/fn,'Original animated walker frames or bitmap type')
(res/'Walkers').mkdir(exist_ok=True)
for key,first in [('peddler',3637),('actor',1129),('carrier',1337),('soldier',6945),('enemy',7369)]:
    w,h=80,80; sheet=bytearray(w*8*h*12*4)
    for fr in range(12):
        for dr in range(8):
            im=s.images[first+(fr%s.images[first].num_animation_sprites)*8+dr]; pixels,iw,ih=s.decode(im)
            # The engine interprets pure red as a translucent ground shadow.
            for off in range(0,len(pixels),4):
                if pixels[off]>245 and pixels[off+1]<10 and pixels[off+2]<10:
                    pixels[off:off+4]=bytes((47,49,42,68))
            ox=dr*w+w//2-im.sprite_offset_x; oy=fr*h+60-im.sprite_offset_y
            for y in range(ih):
                if 0<=oy+y<h*12 and ox>=0 and ox+iw<=w*8:
                    k=((oy+y)*w*8+ox)*4; sheet[k:k+iw*4]=pixels[y*iw*4:(y+1)*iw*4]
    sg3.write_png(res/f'Walkers/{key}.png',sheet,w*8,h*12)
s=sg3.SgFile(cab/'DATA/Zeus_Fonts.sg3')
w,h=48,44; sheet=bytearray(w*16*h*5*4); metrics=[]
for k in range(80):
    im=s.images[871+k]; a,iw,ih=s.decode(im); metrics.append(iw)
    for y in range(ih):
        j=((k//16*h+y)*16*w+k%16*w)*4
        sheet[j:j+iw*4]=a[y*iw*4:(y+1)*iw*4]
sg3.write_png(res/'CityType.png',sheet,16*w,5*h)
write_json('TypeMetrics',dict(widths=metrics))
for f in ['Amolfi','Perifanos','Proi','Eplitha','Eilavia','Mnimio','Oyonos','Zoi','Iremos','Afigisi','Naoss','Fengari','Battle1','Battle2','Battle3','Battle4','Battle_long']:
    p=disc/f'Audio/Music/{f}.mp3';copy(p,'Music');used(p,'Music')
for f in ['button','place_building','collapse','Fire']:
    p=cab/f'Audio/Wavs/{f}.wav';copy(p,'Sound');used(p,'City sound')
for f in ['pdl_i_1','wtb_i_1','art_i_1','Zeu_e_1']:
    p=disc/f'Audio/Voice/Walker/{f}.mp3';copy(p,'Sound');used(p,'Walker or divine voice')
for f in ['mission_victory.wav','campaign_victory.wav']:
    p=disc/'Audio/Music'/f;copy(p,'Sound');used(p,'Victory music')
for p in sorted((disc/'Audio/Voice/Campaign').glob('*.mp3')):
    copy(p, 'Narration')
    used(p, 'Adventure introduction or victory narration')
manifest=cab/'Audio/sound_fxU.txt'
groups=[]; current=None
for line in manifest.read_text(encoding='cp1252').split('LAYER2_START',1)[1].splitlines():
    fields=line.strip().split()
    if not fields: continue
    if fields[0]=='CATEGORY':
        current=dict(category=fields[1],weight=int(fields[2]),clips=[]);groups.append(current)
    elif current and fields[0].lower().endswith('.wav'):
        path=cab/'Audio/Ambient/Layer2'/fields[0]
        if path.exists():
            copy(path,'Ambient',path.name.lower());used(path,'Original city or landscape ambient sound')
            current['clips'].append(path.stem.lower())
write_json('AmbientGroups',dict(items=groups))
used(manifest,'Original ambient sound categories and weights')
for p in sorted((cab/'Audio/Wavs').glob('G_*_sanctify.wav')):
    copy(p,'Sound',p.name.lower());used(p,'Patron blessing sound')
p=cab/'Model/Figure_model_normal.txt';used(p,'Combat and walker ratings')
p=cab/'Audio/music.txt';used(p,'Music sequence')
used(disc/'ReadMe.txt','Controls and city rules')
(app/'CREDITS.md').write_text('# Private asset inventory\n\nSource root: '+str(disc)+'\n\n'+'\n'.join(f'- `{k}` — {v}.' for k,v in sorted(credits.items()))+'\n\nThe 3D terrain, architecture, vegetation, interface and shaders were made for this project. No fal.ai asset was returned.\n\nThe offline importer uses unshield (MIT) and the map and sprite readers in [zeus-poseidon-arm64](https://github.com/nic0lasm/zeus-poseidon-arm64/tree/main/formats). The adventure record layout was cross-checked against the [eZeus campaign reader](https://github.com/MaurycyLiebner/eZeus/blob/6ba92be13551a5506cb71d450db2fd0933075c82/engine/ecampaignreadpak.cpp). Converter licenses are in Tools.\n')
print(len(maps),'maps',len(rules),'building rules',len(houses),'housing records')
