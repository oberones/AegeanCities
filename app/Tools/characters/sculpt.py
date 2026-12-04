"""Model the articulated anatomy, costume and occupational implements."""
import math
from mesh import Sculpture, plus, TAU

GOLD='d5a752'; IRON='75868a'; WOOD='795037'; DARK='483d38'; BONE='ead7ad'
BEASTS={'boar','greatboar','sheep','shorn','wolf','hound','goat','horse','donkey','ox','cow','dragon','hydra'}
MOUNTS={'rider','centaur'}
SEA={'kraken','scylla','fish'}
SKINS=['ca916d','b97d59','d6a581','af7759','d9aa87','aa6e50','c28a66','d1a17b']
HAIR=['50392f','614332','392e29','80583e','55443a','5c4433','857267','312d2c']

def implement(m,p,f):
    x,y,z=p; prop=f.prop
    def pt(a,b,c=0):return(x+a,y+b,z+c)
    def o(a,b,c,w,h,d,col):m.oval(pt(a,b,c),(w,h,d),col)
    def bar(a,b,r,s,col):m.rod(pt(*a),pt(*b),r,s,col)
    def line(points,r,col):m.line([pt(*i) for i in points],r,col)
    def box(a,b,c,w,h,d,col):m.box(pt(a,b,c),(w,h,d),col)
    def blade(cx,cy,cz,width,length,col):
        m.lathe(pt(cx,cy,cz),[(0,.035,.018,0),(.15*length,width,.026,0),(length,.006,.008,.04)],col,4)
    if prop in {'spear','lance','javelin','bident','trident','banner','staff','crook','plumb','thyrsus','switch','torch','wand'}:
        h=.66 if prop not in {'wand','switch','plumb'} else .37
        bar((0,-.65,0),(0,h,0),.026,.019,WOOD)
        if prop in {'spear','javelin','lance','bident','trident'}:
            blade(0,h,0,.058,.20,IRON if prop!='trident' else GOLD)
            if prop in {'bident','trident'}:
                for s in (-1,1):
                    line([(0,h-.08,0),(.12*s,h,0),(.12*s,h+.12,0)],.022,GOLD)
                    blade(.12*s,h+.10,0,.033,.12,GOLD)
        elif prop=='banner':
            bar((-.2,h,0),(.23,h,0),.025,.025,GOLD);box(0,h-.19,0,.38,.35,.03,f.cloth)
            box(0,h-.3,.025,.37,.038,.02,f.trim);o(0,h-.17,.02,.07,.07,.018,GOLD)
        elif prop=='crook':line([(0,h,0),(.04,h+.09,0),(.13,h+.08,0),(.16,h+.01,0)],.027,WOOD)
        elif prop=='thyrsus':o(0,h+.06,0,.085,.13,.085,'96914b')
        elif prop=='torch':
            o(0,h,0,.09,.14,.085,'d98338');o(0,h+.07,.01,.05,.12,.05,'f9cf70')
        elif prop=='plumb':
            line([(0,h,0),(.14,h,0),(.14,-.06,0)],.012,BONE);o(.14,-.1,0,.043,.072,.04,IRON)
        elif prop=='wand':o(0,h+.04,0,.06,.09,.05,GOLD)
    elif prop in {'axe','adze','hammer','mallet','pick','cudgel','chisel','knife','sword','sickle'}:
        bar((0,-.13,0),(0,.36,0),.032,.037,WOOD)
        if prop in {'sword','knife','chisel'}:
            box(0,.10,0,.16,.035,.048,GOLD);blade(0,.11,0,.052,.55 if prop=='sword' else .27,IRON)
        elif prop in {'sickle','pick'}:
            line([(-.19,.25,0),(-.12,.36,0),(.04,.4,0),(.18,.35,0),(.23,.29,0)],.032,IRON)
        elif prop=='cudgel':o(0,.31,0,.085,.23,.086,WOOD)
        elif prop in {'axe','adze'}:
            m.lathe(pt(.09,.28,0),[(0,.12,.025,0),(.09,.14,.045,0),(.16,.10,.04,0)],IRON,6)
        else:box(0,.32,0,.28,.13,.13,WOOD if prop=='mallet' else IRON)
    elif prop in {'bow','moonbow','net','lyre','reins','sling'}:
        if prop in {'bow','moonbow'}:
            line([(0,-.46,.04),(0,-.30,.19),(0,0,.26),(0,.31,.18),(0,.47,.04)],.031,f.trim)
            line([(0,-.46,.04),(0,.47,.04)],.009,BONE)
        elif prop=='lyre':
            o(0,.02,0,.17,.13,.08,WOOD)
            for s in (-1,1): line([(s*.1,.07,0),(s*.20,.23,0),(s*.15,.39,0)],.03,GOLD)
            box(0,.37,0,.32,.04,.04,WOOD)
            for i in range(-2,3):line([(i*.041,.05,.05),(i*.041,.37,0)],.007,BONE)
        elif prop=='net':
            bar((0,-.2,0),(0,.34,0),.024,.024,WOOD)
            ring=[(.14*math.cos(i*TAU/12),.48+.16*math.sin(i*TAU/12),0) for i in range(13)]
            line(ring,.017,WOOD)
            for i in (0,2,4,6,8,10):line([ring[i],(0,.38,-.18),ring[(i+5)%12]],.009,BONE)
        else:line([(0,0,0),(.09,-.2,0),(.16,-.31,0),(.21,-.21,0),(.07,.04,0)],.014,WOOD)
    elif prop=='bucket':
        m.lathe(p,[(-.14,.10,.10,0),(.065,.145,.145,0),(.082,.145,.145,0)],'a68151')
        o(0,.079,0,.128,.008,.128,'66999e')
        line([(-.134,.07,0),(-.09,.22,0),(.09,.22,0),(.134,.07,0)],.014,IRON)
    elif prop in {'jar','flask','cup','bowl','mortar','pan','censer'}:
        small=prop in {'cup','flask','censer'}
        radius=.12 if small else .17
        if prop in {'bowl','cup','pan','mortar','censer'}:
            m.lathe(pt(0,-.04,0),[(0,.055,.055,0),(.04,.08,.08,0),(.11,radius,radius,0),(.14,radius,radius,0)], f.trim if small else 'b2835b')
            o(0,.105,0,radius*.83,.015,radius*.83,DARK)
            if prop=='mortar':bar((0,.08,0),(.075,.24,.04),.035,.03,WOOD)
        else:
            m.lathe(p,[(-.16,.07,.07,0),(-.11,radius,radius,0),(.09,radius,radius,0),(.17,.065,.065,0),(.23,.06,.06,0),(.25,.077,.077,0)],'bb7150')
            for s in (-1,1):line([(s*.055,.18,0),(s*(radius+.035),.17,0),(s*(radius+.035),.06,0),(s*radius,.02,0)],.02,'a55b43')
            m.lathe(p,[(.015,radius+.005,radius+.005,0),(.05,radius+.005,radius+.005,0)],BONE)
    elif prop in {'crate','chest','cart','basket','tray','wool','loaf','roots','onions','grapes','sheaf','flower','fish','sack','bundle','pouch'}:
        if prop=='cart':
            box(0,-.15,.48,.46,.24,.52,WOOD)
            for s in (-1,1):
                bar((s*.23,-.16,.48),(s*.29,-.16,.48),.21,.21,'9e784f')
                line([(s*.25,-.1,.48),(s*.15,0,0)],.032,WOOD)
            for i in range(3):o(.09*(i-1),.02,.5,.09,.12,.1,BONE)
        elif prop in {'crate','chest'}:
            box(0,.03,0,.30,.24,.24,'996a47')
            for s in (-1,1):box(s*.1,.035,0,.027,.25,.25,f.trim)
        elif prop in {'basket','tray'}:
            m.lathe(p,[(-.08,.13,.11,0),(.04,.23,.15,0),(.065,.23,.15,0)],'bd965f')
            for a in range(5):o(.125*math.sin(a*2),.075,.07*math.cos(a*2),.05,.06,.05,['a85336','6f8546','d8b15d'][a%3])
        elif prop in {'roots','sheaf','flower'}:
            for i in range(-2,3):
                line([(0,0,0),(i*.045,.17+abs(i)*.018,0)],.013,'7b8855')
                o(i*.045,.20+abs(i)*.018,0,.035,.07 if prop!='flower' else .04,.03,{'roots':'c48243','sheaf':'dfbf69','flower':'dc929d'}[prop])
        elif prop in {'grapes','onions'}:
            for i in range(8):o(.06*math.sin(i*2),-.022*i,.05*math.cos(i*2),.055,.06,.055,'805b85' if prop=='grapes' else 'c8a08c')
        elif prop=='fish':
            o(0,0,0,.17,.072,.045,'73999b');o(.16,.01,0,.055,.09,.031,'73999b')
        else:
            o(0,0,0,.15,.12 if prop=='loaf' else .16,.13,{'wool':'e6dbbf','loaf':'be8b51','pouch':'8a6143'}.get(prop,'bda681'))
            if prop!='loaf':box(0,.115,0,.15,.026,.13,WOOD)
    elif prop in {'scroll','cloth','tablet','seal','mask','helmet','discus','rock','wreath','scales','keys','lantern','pipes','thunder'}:
        if prop in {'scroll','tablet','cloth'}:
            box(0,.05,0,.20,.23,.035,BONE if prop!='tablet' else '9f7754')
            for s in (-1,1):
                if prop=='scroll':bar((s*.11,-.07,0),(s*.11,.18,0),.03,.03,BONE)
            for i in range(3):box(0,.02+.04*i,.023,.13,.009,.01,f.trim)
        elif prop=='pipes':
            for i in range(6):bar((i*.029,-.03-i*.02,0),(i*.029,.13,0),.016,.016,'d7b569')
        elif prop=='mask':
            o(0,.06,0,.113,.147,.055,'e5c899')
            for s in (-1,1):o(.043*s,.082,.055,.026,.015,.012,DARK)
            o(0,.005,.051,.036,.032,.013,DARK)
        elif prop=='thunder':line([(-.08,-.26,0),(.05,-.04,0),(-.04,-.04,0),(.10,.22,0)],.039,'f5cf64')
        elif prop=='keys':
            for i in range(3):bar((i*.035,-.11,0),(i*.035,.05,0),.014,.014,GOLD);box(i*.035,-.10,.015,.035,.024,.05,GOLD)
        elif prop=='scales':
            bar((0,-.04,0),(0,.23,0),.018,.018,GOLD);bar((-.15,.21,0),(.15,.21,0),.015,.015,GOLD)
            for s in (-1,1):line([(s*.15,.21,0),(s*.15,0,0)],.008,BONE);o(s*.15,0,0,.068,.022,.06,GOLD)
        elif prop=='lantern':box(0,-.07,0,.13,.18,.13,'e0b265');o(0,.045,0,.08,.04,.08,IRON)
        elif prop=='wreath':
            for i in range(10):o(.11*math.sin(i*TAU/10),.11*math.cos(i*TAU/10),0,.039,.033,.033,'a5a357')
        else:o(0,.035,0,.13,.048 if prop=='discus' else .10,.12,GOLD if prop in {'helmet','discus','seal'} else '8a8980')

def leg_to_hem(m,sections,skin):
    rows=[]
    for (x,y,z),radius in sections:
        rows.append([(x+radius*math.sin(TAU*i/7),y,z+radius*math.cos(TAU*i/7)) for i in range(7)])
    m.ring_surface(rows,skin)

def exposed_leg(m,opening,knee,foot,mounted,skin):
    # A shallow forward facet defines the patella. The side profile tapers
    # through the joint, with the same ring edges on the thigh and shin.
    saddle=((1 if knee[0]>0 else -1)*.218,opening[1]-.05,.067)
    upper=saddle if mounted else opening
    sections=[(foot,.043)]
    for height,radius,forward in ((-.085,.059,0),(-.032,.057,.003),
                                  (.008,.059,.009),(.052,.064,.002)):
        end=upper if height>0 else foot
        t=height/(end[1]-knee[1])
        center=(knee[0]+t*(end[0]-knee[0]),knee[1]+height,
                knee[2]+t*(end[2]-knee[2])+forward)
        sections.append((center,radius))
    if mounted:sections.append((saddle,.070))
    sections.append((opening,.059 if mounted else .074))
    leg_to_hem(m,sections,skin)

def human_leg(m,s,side,hip,hem,robe,mounted,skin,trim):
    thigh=(s*.10,hip,0)
    knee=(s*(.19 if mounted else .104),hip-.35,.13 if mounted else .018)
    foot=(s*(.21 if mounted else .106),hip-.67 if mounted else .10,.012)
    # Start the visible leg just inside the hem. Its upper rim follows the
    # garment while the knee and ankle still follow their animated bones.
    opening=(s*(.12 if mounted else .10),hip+hem+.002,.008)
    first_leg_vertex=len(m.points)
    m.bone('Thigh'+side,thigh,'Spine')
    m.bone('Knee'+side,knee,'Thigh'+side)
    if robe:
        leg_to_hem(m,[(foot,.043),(opening,.058)],skin)
    else:
        exposed_leg(m,opening,knee,foot,mounted,skin)
    end_of_leg=len(m.points)
    m.oval(plus(foot,(0,-.042,.052)),(.064,.048,.11),WOOD)
    for h in (.03,.09):m.rod(plus(foot,(0,h,0)),plus(foot,(0,h+.018,0)),.052,.053,trim)
    spine=m.bones.index('Spine')
    lower=m.bones.index('Knee'+side)
    upper=m.bones.index('Thigh'+side)
    # Skin at the hem stays with the tunic. Across the exposed knee, distribute
    # the remaining influence between the thigh and shin over a short bend.
    for i in range(first_leg_vertex,len(m.points)):
        y=m.points[i][1]
        leg_weight=round(255*max(0,min(1,(hip+hem-y)/.22)))
        influences=[(leg_weight,lower)]
        if not robe and i<end_of_leg:
            bend=max(0,min(1,(knee[1]+.052-y)/.11))
            shin_weight=round(leg_weight*bend)
            if shin_weight==0:
                influences=[(leg_weight,upper)]
            elif shin_weight<leg_weight:
                influences=[(shin_weight,lower),(leg_weight-shin_weight,upper)]
        if leg_weight<255:influences.append((255-leg_weight,spine))
        influences.sort(reverse=True,key=lambda pair:pair[0])
        padding=(0,)*(4-len(influences))
        m.weights[i]=tuple(w for w,b in influences)+padding
        m.joints[i]=tuple(b for w,b in influences)+padding

def human(m,f,base=0):
    form=f.form; xw=.90+f.seed[0]/1100; ht=.95+f.seed[1]/2400
    broad=form in {'cuirass','crest','giant','bronze','bull','scale'}
    shoulder=(.235 if broad else .20)*xw
    skin=SKINS[f.seed[2]%len(SKINS)]; hair=HAIR[f.seed[3]%len(HAIR)]
    if form in {'bronze','stone'}:skin=f.cloth;hair=f.trim
    if form=='bull':skin='8a684f'
    mounted=form in MOUNTS
    hip=base+(.65 if mounted else .81)*ht
    chest=hip+.15
    head_pivot=chest+.45*ht
    head=head_pivot-.024
    m.bone('Spine',(0,hip,0),'Root')
    m.lathe((0,hip,0),[(-.03,.15,.12,0),(.12,.16,.125,0),(.32,.21*xw,.14,-.006),(.44,shoulder,.12,0),(.48,.12,.09,0)],f.cloth,12)
    if form in {'cuirass','crest','rider','scale','bronze'}:
        m.lathe((0,hip,0),[(.11,.163,.139,0),(.22,.202,.15,0),(.36,.224,.16,0),(.44,.207,.132,0)],'ae8d58' if form!='scale' else '83938c',12)
    robe=form in {'robe','shawl','noble','wreath','crown','serpent','stone'}
    hem= -.49 if robe and not mounted else -.20
    m.lathe((0,hip,0),[(hem,.22,.166,-.014),(hem+.05,.217,.164,-.012),(.08,.148,.12,0)],f.cloth,20,.09)
    m.lathe((0,hip,0),[(hem+.02,.224,.168,-.014),(hem+.051,.22,.168,-.014)],f.trim,20,.08)
    m.lathe((0,hip,0),[(.07,.162,.132,0),(.122,.162,.132,0)],WOOD,12)
    m.box((.003,hip+.10,.134),(.06,.045,.019),GOLD)
    if form in {'shawl','mantle','noble','crown','wreath','travel','fleece','hood','ragged'}:
        cape='ba9c73' if form=='fleece' else f.trim
        m.lathe((0,hip,0),[(.01,.19,.044,-.125),(.20,.217,.056,-.136),(.405,shoulder+.032,.087,-.06)],cape,10,.08)
        if form=='fleece':
            for i in range(8):m.oval((.18*math.sin(i*TAU/8),hip+.422,.122*math.cos(i*TAU/8)),(.082,.08,.063),cape)
    # The neck follows the spine. Bury its upper end inside the moving jaw.
    m.lathe((0,head,0),[(hip+.43-head,.078,.068,-.009),(-.025,.062,.058,-.009),
                         (.079,.060,.055,-.008)],skin,12)
    m.bone('Head',(0,head_pivot,0),'Spine')
    m.lathe((0,head,0),[(.004,.052,.047,-.004),(.025,.062,.08,.025),(.066,.112,.109,.01),
                        (.16,.131,.125,0),(.248,.119,.113,-.003),(.278,.082,.079,-.005)],skin,12)
    m.oval((0,head+.175,.123),(.031,.049,.037),skin)
    if form=='giant':m.oval((0,head+.213,.121),(.047,.031,.015),BONE);m.oval((0,head+.214,.134),(.014,.019,.009),DARK)
    else:
        for s in (-1,1):
            m.oval((s*.051,head+.193,.112),(.018,.011,.009),DARK)
            m.rod((s*.033,head+.214,.117),(s*.076,head+.213,.099),.009,.007,hair,5)
            m.oval((s*.122,head+.151,0),(.027,.042,.025),skin)
    m.rod((-.03,head+.09,.117),(.03,head+.09,.117),.007,.006,'9b6655')
    m.lathe((0,head,0),[(.208,.136,.121,-.012),(.255,.13,.123,-.013),(.303,.085,.084,-.012)],hair,11)
    haircut=f.seed[4]%4
    if haircut==0 or form in {'noble','shawl','wreath','serpent'}:
        m.oval((0,head+.16,-.121),(.099,.111,.088),hair)
    if haircut==1 or form in {'crown','giant','satyr'}:
        m.lathe((0,head,0),[(.012,.047,.07,.043),(.055,.103,.098,.025),(.115,.119,.099,.017)],hair)
    if form in {'helmet','cuirass','crest','rider','wingcap','cap','hat','hood'}:
        c=GOLD if form in {'helmet','cuirass','crest','rider','wingcap'} else f.trim
        m.lathe((0,head,0),[(.215,.145,.139,0),(.249,.148,.144,-.006),(.32,.099,.105,-.018),(.341,.039,.038,-.02)],c,12)
        if form=='hat':m.oval((0,head+.228,0),(.223,.024,.195),c,12)
        if form in {'crest','cuirass','rider'}:
            m.oval((0,head+.347,-.046),(.043,.10,.183),f.cloth)
            for s in (-1,1):m.oval((s*.122,head+.16,.021),(.025,.088,.048),c)
        if form=='wingcap':
            for s in (-1,1):m.rod((s*.11,head+.27,0),(s*.21,head+.40,-.04),.046,.008,BONE)
        if form=='hood':m.oval((0,head+.18,-.09),(.145,.158,.12),c)
    if form in {'crown','wreath'}:
        m.lathe((0,head,0),[(.238,.139,.132,0),(.27,.137,.13,0)],GOLD if form=='crown' else '799154',12)
        for i in range(7):
            a=TAU*i/7; p=(.12*math.cos(a),head+.272,.116*math.sin(a))
            m.rod(p,plus(p,(.022*math.cos(a),.069,.022*math.sin(a))),.032,.004,f.trim)
    if form in {'bull','satyr'}:
        for s in (-1,1):
            p=(s*.106,head+.256,0);q=(s*.209,head+.316,.011)
            m.rod(p,q,.048,.033,BONE);m.rod(q,(s*.236,head+.399,.035),.034,.003,BONE)
        if form=='bull':m.oval((0,head+.124,.145),(.121,.097,.105),skin)
    if form=='serpent':
        for i in range(8):
            a=i*TAU/8;p=(.08*math.cos(a),head+.246,.08*math.sin(a))
            q=(.18*math.cos(a),head+.33,.18*math.sin(a));r=(q[0],q[1]+.018,q[2]+.075)
            m.rod(p,q,.03,.025,'53806c');m.oval(r,(.035,.027,.075),'638873')
    if form in {'bronze','stone'}:
        for s in (-1,1):m.oval((s*.052,head+.19,.121),(.022,.012,.01),f.trim)
    for s,side in ((-1,'L'),(1,'R')):
        arm=(s*shoulder,hip+.40,0);elbow=plus(arm,(s*.036,-.228,.011));hand=plus(elbow,(s*.005,-.213,.045))
        m.bone('Arm'+side,arm,'Spine')
        m.oval(arm,(.077,.086,.08),f.trim if broad else f.cloth)
        m.rod(arm,elbow,.072,.05,skin)
        m.bone('Elbow'+side,elbow,'Arm'+side);m.oval(elbow,(.051,.055,.052),skin)
        m.rod(elbow,hand,.056,.036,skin);m.oval(hand,(.046,.065,.046),skin)
        if broad:m.rod(plus(elbow,(0,-.06,.012)),plus(hand,(0,.035,0)),.06,.045,f.trim)
        if s==1 and f.prop!='handcart':implement(m,plus(hand,(0,0,.047)),f)
        if s==-1 and f.id=='superintendent':
            from dataclasses import replace
            implement(m,plus(hand,(0,-.14,.06)),replace(f,prop='bucket'))
        if s==-1 and (form in {'cuirass','crest','scale'} or f.act=='Brace shield'):
            center=plus(hand,(-.056,.145,.018));m.oval(center,(.065,.293,.257),f.trim,12)
            m.oval(plus(center,(-.022,0,0)),(.058,.261,.224),f.cloth,12)
            m.oval(plus(center,(-.071,0,0)),(.039,.078,.079),GOLD)
        if form=='centaur':continue
        human_leg(m,s,side,hip,hem,robe,mounted,skin,f.trim)

def muzzle(m,p,kind,col,trim):
    x,y,z=p
    def at(a,b,c):return(x+a,y+b,z+c)
    stout=kind in {'ox','cow','boar','greatboar','dragon'}
    m.oval(p,(.157 if stout else .13,.16,.19),col)
    m.oval(at(0,-.059,.174),(.126 if stout else .096,.092,.14),trim if kind in {'ox','cow','sheep','shorn'} else col)
    for s in (-1,1):
        m.oval(at(s*.106,.052,.12),(.024,.026,.028),GOLD if kind in {'hound','dragon','hydra'} else DARK)
        m.rod(at(s*.073,.113,-.018),at(s*.142,.21+(.11 if kind=='donkey' else 0),-.044),.049,.013,col)
        if kind in {'ox','cow','goat','dragon','hydra'}:
            a=at(s*.095,.096,-.045);b=at(s*.21,.155,-.09);c=at(s*.245,.23,-.14)
            m.rod(a,b,.048,.032,BONE);m.rod(b,c,.032,.005,BONE)
        if kind in {'boar','greatboar','hound','wolf','hydra','dragon','scylla'}:
            m.rod(at(s*.086,-.075,.244),at(s*.128,-.003 if 'boar' in kind else -.146,.266),.032,.004,BONE)

def quadruped(m,f):
    kind='horse' if f.form in MOUNTS else f.form
    hoof=kind in {'horse','donkey','goat','sheep','shorn','ox','cow'}
    tall=kind in {'horse','donkey','ox','cow','hydra','dragon'}
    body=.48 if kind=='hydra' else .91 if tall else .53
    radius=.28 if kind in {'ox','cow','greatboar','dragon','hound'} else .218
    length=.72 if kind=='hydra' else .58 if tall else .40
    col=f.cloth if f.form not in MOUNTS else ['976a4a','706357','ab8059','795749'][f.seed[6]%4]
    trim=f.trim if f.form not in MOUNTS else '4c3c34'
    m.bone('Haunch',(0,body,0),'Root')
    m.oval((0,body,0),(radius,.245 if tall else .188,length),col,12)
    if kind in {'sheep','greatboar','boar'}:
        for i in range(9):
            z=(i-4)*.079
            if kind=='sheep':
                for s in (-1,1):m.oval((s*.113,body+.056,z),(.137,.176,.148),col,8)
            else:m.rod((0,body+.15,z),(0,body+.24+.04*math.cos(i),z-.04),.052,.009,DARK)
    if f.form=='rider' or kind=='donkey':
        m.oval((0,body+.17,0),(radius+.018,.094,.28),f.trim)
        if kind=='donkey':
            for s in (-1,1):m.box((s*.22,body,.0),(.19,.31,.39),'b99764')
    neckheight=.32 if tall else .12
    if f.form!='centaur':
        count=3 if kind=='hound' else 5 if kind=='hydra' else 1
        for i in range(count):
            u=i-(count-1)*.5;spread=.24*u
            base=(spread*.33,body+.017,length*.64)
            head=(spread,body+neckheight+(.20 if kind=='hydra' else 0)+.05*math.cos(u*2),length+.107-abs(u)*.073)
            m.bone('Neck'+str(i),base,'Haunch')
            if kind=='hydra':
                head=plus(head,(.055*math.sin(i*2),.43-.055*abs(u),.04*math.cos(i*2)))
                bend=plus(base,(spread*.75,.34,-.08))
                upper=plus(head,(-.06*math.sin(i*2),-.23,-.12))
                m.rod(base,bend,.107,.086,col);m.rod(bend,upper,.087,.069,col);m.rod(upper,head,.07,.056,col)
                for j in range(3):
                    p=plus(upper,(0,j*.052,-.04+j*.031))
                    m.rod(p,plus(p,(0,.05,-.045)),.028,.003,trim)
            else:m.rod(base,head,.137 if count==1 else .086,.085,col)
            m.bone('Muzzle'+str(i),head,'Neck'+str(i));muzzle(m,head,kind,col,trim)
            if f.form=='rider':
                for sign in (-1,1):
                    m.line([plus(head,(sign*.115,.045,.03)),plus(head,(sign*.105,-.055,.19)),
                            plus(head,(sign*.085,-.065,.25))],.014,'664832')
            if kind=='horse':
                for j in range(5):m.oval((0,head[1]-.035*j,head[2]-.10-.038*j),(.045,.08,.074),DARK)
    for s,side in ((-1,'L'),(1,'R')):
        for sign,leg in ((1,'Fore'),(-1,'Hind')):
            joint=(s*radius*.67,body-.035,sign*length*.57)
            knee=plus(joint,(0,-body*.45,-.07 if sign<0 else .014))
            foot=(joint[0],.082,joint[2]+(.026 if sign>0 else -.026))
            m.bone(leg+side,joint,'Haunch');m.rod(joint,knee,.093,.058,col)
            m.bone(leg+'Shin'+side,knee,leg+side);m.rod(knee,foot,.058,.034,col)
            m.oval(plus(foot,(0,-.035,.028)),(.054,.046,.074),DARK if hoof else trim)
    tail=(0,body+.10,-length*.84)
    m.bone('Tail',tail,'Haunch')
    tip=plus(tail,(0,-.36 if hoof else -.10,-.27 if hoof else -.39))
    m.rod(tail,tip,.048,.022,col)
    m.oval(tip,(.056,.107,.067),trim)
    if kind=='dragon':
        for s,side in ((-1,'L'),(1,'R')):
            p=(s*.13,body+.10,.15);m.bone('Wing'+side,p,'Haunch')
            a=plus(p,(s*.47,.35,-.08));b=plus(a,(s*.40,-.09,-.27))
            c=plus(p,(s*.39,.10,-.55));d=plus(p,(0,-.02,-.36))
            for tri in ((p,a,d),(a,c,d),(a,b,c)):
                m.polygon(tri,'b88b62');m.polygon(tri[::-1],'967550')
            for u,v in ((p,a),(a,b),(a,c)):m.rod(u,v,.033,.012,col)
    if f.form in MOUNTS:
        first_bone=len(m.bones);first_vertex=len(m.points)
        human(m,f,body-.27 if f.form=='rider' else body-.43)
        if f.form=='centaur':
            offset=(0,0,length*.57)
            for bone in m.bones[first_bone:]:m.rest[bone]=plus(m.rest[bone],offset)
            for i in range(first_vertex,len(m.points)):m.points[i]=plus(m.points[i],offset)

def marine(m,f):
    fish=f.form=='fish';scylla=f.form=='scylla';height=.65 if not fish else .34
    m.bone('Mantle',(0,height,0),'Root')
    m.oval((0,height,0),(.29 if not fish else .115,.33 if not fish else .16,.33),f.cloth,12)
    for s in (-1,1):m.oval((s*.19 if not fish else s*.09,height+.056,.20),(.041,.047,.036),GOLD)
    if fish:
        p=(0,height,-.22);m.bone('Tail',p,'Mantle')
        for s in (-1,1):m.rod(p,(0,height+s*.155,-.50),.083,.013,f.trim)
        return
    for i in range(8 if not scylla else 6):
        a=i*TAU/(8 if not scylla else 6);dx,dz=math.sin(a),math.cos(a)
        base=(dx*.20,height-.09,dz*.20)
        knee=(dx*.40,height-.39,dz*.40);tip=(dx*.62,.09,dz*.62)
        m.bone('Arm'+str(i),base,'Mantle');m.rod(base,knee,.104,.081,f.cloth)
        m.bone('Curl'+str(i),knee,'Arm'+str(i));m.rod(knee,tip,.084,.046,f.cloth)
        tangent=(-dz,0,dx)
        curve=plus(tip,(dx*.115-.09*dz,.045,dz*.115+.09*dx))
        end=plus(curve,(tangent[0]*.085,.11,tangent[2]*.085))
        m.rod(tip,curve,.053,.036,f.cloth);m.rod(curve,end,.037,.009,f.trim)
        for j in range(3):m.oval(plus(knee,(dx*.075*j,-.07*j,dz*.075*j)),(.041,.024,.042),f.trim)
        if scylla and i%2==0:
            m.bone('Jaw'+str(i),end,'Curl'+str(i));muzzle(m,end,'scylla',f.cloth,f.trim)

def model(f):
    m=Sculpture();m.bone('Root',(0,0,0))
    if f.form in BEASTS|MOUNTS:quadruped(m,f)
    elif f.form in SEA:marine(m,f)
    else:human(m,f)
    if f.prop == 'handcart':
        from handcart import household_cart
        household_cart(m)
    return m
