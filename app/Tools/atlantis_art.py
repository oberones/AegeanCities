"""Run with Blender in background mode from app/. Dimensions in city tiles."""
import json
from math import sin, cos, pi
from pathlib import Path
import bpy
from mathutils import Vector

root = Path(__file__).resolve().parents[1]
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.context.preferences.filepaths.save_version = 0
ivory, sand, chalk, clay, cedar = 'ead7ac', 'c69b67', 'fff2cf', 'c65b38', '60392c'
blue, sea, jade, gold, dark = '235188', '12727c', '4db8ab', 'edaf4c', '18374a'
leaf, grape, bronze, wine = '719443', '65315d', 'a96531', 'a43c39'
vertices, faces, colors = [], [], []


def face(points, color):
    faces.append(tuple(range(len(vertices), len(vertices)+len(points))))
    vertices.extend(points)
    colors.extend([tuple(int(color[i:i+2], 16)/255 for i in (0,2,4))+(1,)]*len(points))


def solid(a, b, color):
    face(a[::-1],color)
    face(b,color)
    for i in range(len(a)):
        face([a[i-1],a[i],b[i],b[i-1]],color)


def box(x,y,z,w,d,h,color,taper=1):
    solid(*[[(x+w*i*t/2,y+d*j*t/2,z+k) for i,j in ((-1,-1),(1,-1),(1,1),(-1,1))]
            for k,t in ((0,1),(h,taper))],color)


def rod(a,b,r,color,tip=None,n=8):
    vec=(Vector(b)-Vector(a)).normalized()
    u=vec.orthogonal().normalized()
    v=vec.cross(u)
    solid(*[[Vector(p)+s*(u*cos(i*2*pi/n)+v*sin(i*2*pi/n)) for i in range(n)]
            for p,s in ((a,r),(b,r if tip is None else tip))],color)


def orb(x,y,z,r,color,width=1,height=1):
    rings=[]
    for k in range(6):
        a=pi*(k/5-.5)*.94
        rings.append([(x+r*width*cos(a)*cos(i*pi/5),y+r*cos(a)*sin(i*pi/5),z+r*height*sin(a)) for i in range(10)])
    for a,b in zip(rings,rings[1:]):
        for i in range(10):
            face([a[i-1],a[i],b[i],b[i-1]],color)
    face(rings[0][::-1],color)
    face(rings[-1],color)


def post(x,y,z,h,r=.07,c=ivory):
    rod((x,y,z),(x,y,z+h),r,c,r*.82)
    for a,t in ((0,blue),(h-.09,blue),(h-.04,gold)):
        rod((x,y,z+a),(x,y,z+a+.045),r*1.38,t)


def finish(key):
    mesh=bpy.data.meshes.new(key)
    mesh.from_pydata(vertices,[],faces)
    attr=mesh.color_attributes.new(name='Stone',type='BYTE_COLOR',domain='CORNER')
    for loop,color in zip(attr.data,colors):
        loop.color_srgb=color
    obj=bpy.data.objects.new(key,mesh)
    bpy.context.collection.objects.link(obj)
    obj.location=(len(bpy.context.scene.objects)%10*8,len(bpy.context.scene.objects)//10*8,0)
    vertices.clear()
    faces.clear()
    colors.clear()


def hall(x,y,w,d,h,c=sea,z=.08):
    box(x,y,z,w,d,h,ivory,.96)
    for a,t in [(0,sand),(.12,c),(h-.08,c),(h,gold),(h+.05,chalk)]:
        box(x,y,z+a,w+.04,d+.04,.055,t)
    box(x,y,z+h+.1,w*.9,d*.9,.045,c)
    box(x,y-d/2-.014,z,w*.22,.046,h*.65,cedar)
    for s in (-1,1):
        box(x+w*s*.31,y-d/2-.009,z+h*.42,w*.14,.05,h*.27,dark)
        box(x+w*s*.31,y-d/2-.015,z+h*.4,w*.18,.06,.035,gold)
        box(x+s*w/2,y,z+h*.44,.035,d*.55,h*.19,blue)


def palm(x,y,h):
    rod((x,y,.04),(x+.06,y,h),.06,cedar,.04)
    for i in range(7):
        a=i*2*pi/7
        rod((x+.06,y,h),(x+.06+.26*cos(a),y+.26*sin(a),h+.16*sin(a*3)),.105,leaf if i%2 else '497549',.018,5)


def figure(c=sea,skin='bb7851',cloak=True):
    # Body and independently pivoted limbs share rest coordinates with the player rig.
    rod((0,0,.68),(0,0,1.31),.21,c,.31)
    rod((0,0,.55),(0,0,.92),.32,c,.21)
    rod((0,0,.88),(0,0,.95),.242,gold)
    orb(0,0,1.52,.225,skin,1,1.18)
    orb(0,.03,1.64,.236,cedar)
    rod((0,0,1.62),(0,0,1.69),.248,gold)
    for x in (-.084,.084):
        box(x,-.208,1.51,.042,.03,.036,dark)
    if cloak:
        box(0,.255,.34,.69,.12,.99,c,.77)


def sanctuary(key):
    k=2 if key=='temple' else int(key[3:]) if key.startswith('god') else 14
    paint=[blue,sea,leaf,bronze,'598162',wine,clay,jade,blue,cedar,grape,dark,clay,sea,gold][k]
    for j in range(3):
        box(0,0,.08+j*.12,3.78-.26*j,3.78-.26*j,.12,(sand,paint,ivory)[j])
    for side in (-1,1):
        for j in range(5):
            post(side*1.36,j*.66-1.32,.44,1.22,.13)
        box(side*1.36,0,1.66,.41,3.18,.2,paint)
        box(side*1.36,0,1.86,.44,3.26,.07,gold)
    hall(0,1,2.2,.75,1.42,paint,.44)
    rod((0,-.22,.44),(0,-.22,.8),.58,paint,.48,12)
    for side in (-1,1):
        post(side*.89,-1.33,.44,.48)
        orb(side*.89,-1.33,1,.12,gold,1,1.5)
    if k in (1,13):
        rod((0,-.2,.8),(0,-.2,1.85),.35,bronze,.22)
        orb(0,-.2,2.01,.23,gold)
        for s in (-1,1):
            rod((0,-.2,1.64),(s*.52,-.2,2.36),.127,bronze,.09)
        if k==13:
            orb(0,-.2,2.77,.69,sea)
            rod((0,-.2,2.71),(0,-.2,2.8),.71,gold,n=18)
        else:
            box(0,-.79,.45,1.8,1.22,.05,jade)
            rod((.6,-.23,1),(.6,-.23,2.95),.047,gold)
            for s in (-1,1):
                rod((.6,-.23,2.52),(.6+s*.2,-.23,2.6),.04,gold)
                rod((.6+s*.2,-.23,2.6),(.6+s*.2,-.23,2.91),.04,gold,.01)
                orb(s*.57,-1.14,.79,.13,sea,1.65)
                rod((s*.68,-1.14,.78),(s*.89,-1.14,.57),.097,sea,.043)
                rod((s*.49,-1.14,.78),(s*.23,-1.14,.74),.072,sea,.018)
                rod((s*.92,-.48,.46),(s*.92,-.48,1.02),.135,chalk,.09)
                orb(s*.92,-.48,1.1,.099,gold)
    else:
        # Distinct sacred standards and altar colors.
        rod((0,-.22,.8),(0,-.22,1.29),.25,paint,.17)
        rod((0,-.35,1.74),(0,-.15,1.74),.47,gold,n=5+k%6)
        for j in range(3+k%7):
            a=j*pi*2/(3+k%7)
            rod((0,-.39,1.74),(.36*sin(a),-.39,1.74+.36*cos(a)),.045,paint)
        if k in (2,10,12):
            for s in (-1,1):
                palm(s*.72,.33,1.32)
                orb(s*.72,.28,1.28,.112,clay if k==12 else grape)


def building(key,w,d,tier):
    box(0,0,0,w-.05,d-.05,.08,sand)
    c=[sea,blue,clay,'2e8888'][sum(map(ord,key))%4]
    if key.startswith('god') or key in ('temple','olympus'):
        sanctuary(key)
    elif key in ('road','avenue','block','bridge'):
        for j in range(5):
            box(0,(j-2)*.19,.08,.94,.18,.014,cedar if key=='bridge' else ivory if j%2 else 'd9b889')
        for side in (-1,1):
            if key!='road':
                box(side*.395,0,.098,.06,.99,.025,sea)
            if key in ('block','bridge'):
                for j in (-1,1):post(side*.396,j*.4,.086,.32,.052,bronze)
                box(side*.395,0,.36,.055,.92,.061,cedar)
        if key=='block':box(0,0,.31,.92,.1,.11,clay)
    elif key in ('garden','olive','grape','pasture','goat'):
        box(0,0,.08,w-.15,d-.15,.02,leaf)
        if key=='garden':
            palm(.06,.07,.93)
            for j in range(6):orb(.29*cos(j),.29*sin(j),.12,.065,clay if j%2 else chalk)
        elif key in ('olive','grape'):
            rod((0,0,.08),(0,0,.68),.062,cedar)
            for j in range(5):
                orb(.18*cos(j*1.25),.18*sin(j*1.25),.57+.08*sin(4*j),.21,'698954')
                if key=='grape':orb(.26*cos(j*1.25),.26*sin(j*1.25),.44,.089,grape)
        else:
            for j in (-1,1):
                box(0,j*(d*.5-.08),.24,w-.08,.047,.06,cedar)
                for k in (-1,1):box(k*(w*.5-.09),j*(d*.5-.08),.08,.06,.066,.3,ivory)
    elif key=='pyramid':
        for i in range(8):
            box(0,0,.08+.3*i,4.78-.51*i,4.78-.51*i,.31,ivory if i%3 else sea,.945)
            box(0,-2.32+i*.252,.09+i*.3,.7,.32,.33,gold)
        box(0,0,2.49,.74,.74,.55,gold,.09)
    elif key in ('hippodrome','stadium','theatre'):
        for s in (-1,1):
            for i in range(4):
                box(0,s*(.7+i*.33),.08,w-.4,.33,.19+i*.19,ivory if i!=2 else blue)
            for x in [-w*.38,0,w*.38]:
                post(x,s*1.68,.86,.64)
            box(0,s*1.68,1.5,w-.12,.44,.1,sea)
            rod((s*w*.33,0,.08),(s*w*.33,0,.7),.18,gold,.017)
        box(0,0,.08,w*.66,.18,.11,blue)
    elif key in ('house','elite'):
        if tier<0:
            box(0,0,.09,1.28,.74,.3,cedar,.75)
            return
        h=.5+.105*tier
        hall(-.12*w,.1*d,.55*w,.58*d,h,sea if tier<3 else blue)
        if tier>=2 or w>2:hall(.245*w,.12*d,.27*w,.54*d,h*.72,clay)
        if tier>=4 or w>2:hall(-.13*w,.15*d,.4*w,.36*d,.45+tier*.055,sea,h+.22)
        if tier>=1 or w>2:
            for x in (-.32*w,.03*w):post(x,-.36*d,.08,h*.58,.049)
            box(-.15*w,-.29*d,h*.58+.08,.47*w,.23*d,.055,blue)
        if w>2:
            for j in range(4):post(-1.4+j*.54,-1.65,.08,1.1,.1)
            box(-.6,-1.65,1.17,2.04,.38,.13,gold)
        palm(.32*w,-.28*d,.58+tier*.07)
    elif key in ('wall','tower','guard','maintenance'):
        h=1 if key=='wall' else 1.75
        box(0,0,.08,w*.92,d*.85,h,ivory,.87)
        box(0,0,h,w*.9,d*.88,.15,blue)
        for x in (-1,0,1):
            for y in (-1,1):box(x*.34*w,y*.34*d,h+.15,w*.18,d*.17,.19,gold)
        if key!='wall':box(0,-.43*d,.1,.48,.08,.85,cedar)
    elif key in ('fish','wharf','urchin','trade','market','ranch'):
        box(0,0,.08,w*.91,d*.91,.12,cedar)
        for x in (-1,1):
            for y in (-1,1):post(x*.34*w,y*.31*d,.18,.94,.082,bronze)
        for j in range(9):
            box((j-4)*w*.095,.13,1.12,w*.095,d*.8,.09,ivory if j%2 else c)
        for j in range(3):
            box((j-1)*w*.24,-d*.19,.2,w*.21,.46,.27,bronze)
            for n in range(3):orb((j-1)*w*.24+(n-1)*.094,-d*.19,.48,.08,[gold,leaf,clay][j] if key=='market' else jade)
        if key in ('wharf','fish','urchin'):
            rod((0,0,1.16),(0,0,1.9),.044,cedar)
            box(.2,0,1.63,.41,.04,.22,clay)
    elif key in ('granary','store','mint','wine'):
        for side in (-1,1):
            x=side*.22*w
            h=1.27 if key=='granary' else .95
            rod((x,0,.08),(x,0,h),.21*w,ivory)
            rod((x,0,h),(x,0,h+.38),.23*w,c,.06)
            for z in (.23,h-.12):rod((x,0,z),(x,0,z+.07),w*.22,gold)
            box(x,-w*.205,.12,.24,.078,.38,cedar)
    elif key in ('wheat','carrot','onion'):
        hall(.69,.66,.93,.98,.66,c)
        for j in range(7):
            for n in range(6 if j<4 else 3):
                x,y=j*.37-1.12,n*.4-1.04
                rod((x,y,.08),(x+.05,y,.49),.086,gold if key=='wheat' else leaf,.045,4)
    elif key=='well':
        rod((0,0,.08),(0,0,.42),.78,blue,n=14)
        rod((0,0,.42),(0,0,.45),.66,jade,n=14)
        post(0,0,.45,.75,.12)
        orb(0,0,1.23,.16,gold)
    else:
        hall(0,.1*d,.76*w,.61*d,.56+.19*w,c)
        for j in range(w+1):
            post((j/w-.5)*w*.7,-.35*d,.08,.52+.15*w,.073)
        box(0,-.29*d,.6+.15*w,w*.84,d*.21,.09,c)
        if key in ('bronze','armor','sculpture','press','quarry','timber'):
            box(.23*w,.17*d,.97,.34,.38,.95,bronze,.64)
            box(.23*w,.17*d,1.91,.33,.37,.12,dark)
            for j in range(3):box(-.35+j*.28,-.43*d,.09,.22,.21,.17,[gold,sand,bronze][j])
        elif key in ('palace','college','gym','hall','healer','drama','tax','podium'):
            hall(.05,.17*d,w*.5,.38*d,.5,blue,.78+.19*w)
            for side in (-1,1):palm(side*.37*w,-.38*d,.92)
        else:
            palm(.29*w,-.35*d,.9)


for rule in json.loads((root/'Assets/Resources/CityRules.json').read_text())['buildings']:
    key=rule['key']
    if rule.get('episodeOnly') or key=='clear':
        continue
    for tier in range(-1,7) if key=='house' else range(5) if key=='elite' else [0]:
        building(key,rule['w'],rule['h'],tier)
        finish(key+(str(tier) if key in ('house','elite') else ''))

for key,color in [('Atalanta',jade),('Jason',wine),('Perseus',blue),('Odysseus',dark),('Hera',chalk),('Atlas',bronze),('Talos',bronze),('Sparti',wine),('Amazon',sea)]:
    skin=bronze if key=='Talos' else 'bc7950'
    figure(color,skin)
    if key=='Atlas':orb(0,0,2.28,.6,sea)
    if key=='Hera':
        for j in range(5):rod(((j-2)*.085,0,1.69),((j-2)*.1,0,1.99-abs(j-2)*.05),.055,gold,.014)
    if key in ('Perseus','Sparti','Talos'):
        orb(0,0,1.68,.24,gold)
        box(0,.04,1.76,.07,.52,.28,clay)
    finish(key)
    rod((0,0,0),(0,0,-.39),.112,skin,.086)
    rod((0,0,-.39),(0,-.21,-.65),.091,gold,.07)
    if key in ('Atalanta','Amazon'):
        rod((0,-.21,-.07),(0,-.21,-1.23),.009,ivory)
        for i in range(7):
            a,b=i*pi/7,(i+1)*pi/7
            rod((0,-.21-.28*sin(a),-.65+.58*cos(a)),(0,-.21-.28*sin(b),-.65+.58*cos(b)),.031,cedar)
    elif key!='Atlas':
        rod((0,-.22,-1),(0,-.22,.45),.036,bronze)
        rod((0,-.22,.45),(0,-.22,.71),.082,ivory,.008)
    finish(key+'Arm')
for name,skin in [('FreeArm','bc7950'),('TalosFreeArm',bronze)]:
    rod((0,0,0),(0,0,-.39),.112,skin,.086)
    rod((0,0,-.39),(0,-.21,-.65),.091,gold,.07)
    orb(0,-.21,-.65,.082,skin)
    finish(name)
rod((0,0,0),(0,0,-.65),.116,'b36f4b',.086)
box(0,-.053,-.75,.18,.28,.15,cedar)
finish('Stride')
for key,c in [('Scylla',blue),('Kraken',sea),('Chimera',clay),('Cerberus',dark),('Dragon',leaf)]:
    orb(0,0,.63,.56,c,1.38)
    heads={'Scylla':6,'Kraken':1,'Chimera':3,'Dragon':1,'Cerberus':3}[key]
    for i in range(heads):
        x=(i-(heads-1)/2)*.52
        z=1.7+.36*cos(i*4) if key=='Scylla' else 1.16-x*x*.58
        hue=[gold,clay,leaf][i] if key=='Chimera' else c
        rod((0,0,.65),(x,-.49,z),.19,hue,.13)
        orb(x,-.49,z,.266,hue)
        box(x,-.73,z-.09,.4,.34,.19,hue)
        for s in (-1,1):
            orb(x+s*.129,-.697,z+.072,.052,gold)
            rod((x+s*.116,-.84,z-.04),(x+s*.125,-.86,z-.2),.041,chalk,.007)
            rod((x+s*.135,-.45,z+.12),(x+s*.21,-.35,z+.42),.086,ivory,.006)
    if key not in ('Scylla','Kraken'):
        rod((0,.12,.53),(0,1.25,.97),.18,c,.035)
        for j in (-1,1):
            for s in (-1,1):rod((j*.42,s*.31,.63),(j*.48,s*.41,0),.17,c,.09)
            if key in ('Chimera','Dragon'):
                rod((0,.1,.76),(j*1.29,.42,1.63),.27,c,.02)
    finish(key)
for i in range(5):
    a,b=i*.42,(i+1)*.42
    rod((sin(a),0,1-cos(a)),(sin(b),0,1-cos(b)),.15-i*.024,sea,.126-i*.024)
    orb(sin(a),-.1,1-cos(a),.064,ivory)
finish('Tendril')
box(0,0,0,.68,1.77,.36,cedar,1.28)
box(0,0,.34,.88,2.3,.11,gold)
post(0,0,.42,1.86,.047,cedar)
for i in range(7):
    box(.17*(i-3),0,.91,.17,.065,1.13,ivory if i!=3 else sea)
for s in (-1,1):
    for i in range(6):
        rod((s*.32,(i-2.5)*.32,.3),(s*.93,(i-2.5)*.32-.37,-.05),.023,bronze)
finish('Trireme')
# The broken quay, fallen columns and flooded causeway stay visible at the actual lost sites.
for key in ('BrokenQuay','BrokenCrossing','SunkenTemple'):
    n=7 if key=='SunkenTemple' else 4
    for i in range(n):
        x=.42*(i-(n-1)/2)
        h=.16+.08*sin(4*i)
        box(x,.06*cos(i),-.12,.36,.57,h+.1,cedar if key=='BrokenQuay' else sand)
        if key=='SunkenTemple':
            rod((x,0,0),(x+.21*cos(i*4),.15*sin(i),.85+.63*sin(i*4)),.14,ivory,.105)
            if i%2:box(x,-.21,.22,.35,.32,.08,sea)
        elif i%2:rod((x,0,0),(x+.12,.08,.49),.065,bronze)
    finish(key)
bpy.ops.wm.save_as_mainfile(filepath=str(root/'Art/Buildings/Atlantis.blend'),compress=True)
bpy.ops.export_scene.fbx(filepath=str(root/'Assets/Resources/Buildings/Atlantis.fbx'),
                         use_mesh_modifiers=True,colors_type='SRGB',bake_anim=False,
                         add_leaf_bones=False,axis_forward='-Z',axis_up='Y',bake_space_transform=True)
