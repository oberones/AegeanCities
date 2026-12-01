"""Pose the entire rig in place. Travel, gestures and one-shot actions have distinct timing."""
import math
from mesh import TAU
from sculpt import BEASTS, SEA, MOUNTS

def poses(f,m,clip,t):
    pose={}
    def turn(b,x=0,y=0,z=0):
        if b in m.rest:pose[b,'rotation']=(x,y,z)
    def shift(b,x,y,z):
        if b in m.rest:pose[b,'translation']=(x,y,z)
    step=.83+f.seed[6]/580
    wave=math.sin(TAU*t); swing=math.cos(TAU*t); beat=(1-swing)*.5
    # A wind-up, quick accent and slower recovery form the signature gestures.
    peak=.40+f.seed[7]/1400
    u=t/peak if t<peak else (1-t)/(1-peak)
    hit=math.sin(max(0,u)*math.pi*.5)**2
    prep=math.sin(min(1,t/(peak*.63))*math.pi)
    walk=clip in {'Walk','Run','Patrol','Carry','Swim'}; act=clip==f.act; hurt=clip=='Recoil'
    down=clip=='Fall'; arrive=clip=='Appear'; leave=clip=='Depart'
    power=clip in {'Bless','Smite','Celebrate','Challenge','Rear','Graze'}
    mount=f.form in MOUNTS
    animal=f.form in BEASTS or mount
    if down:
        ease=t*t*(3-2*t)
        turn('Root',-70*ease,8*ease,28*ease);shift('Root',0,.15*ease,0)
    elif arrive or leave:
        e=t if leave else 1-t
        turn('Root',0,75*e,0);shift('Root',0,-2.8*e*e,0)
    if animal:
        stride=1 if walk else .08 if not act else .32
        turn('Haunch',2*swing*stride-(18*hit if act and f.act in {'Rear','Gore','Horn rush'} else 0),0,1.4*wave*stride)
        shift('Haunch',0,(abs(wave)*.048 if walk else beat*.009),0)
        for j,side in enumerate(('L','R')):
            for k,leg in enumerate(('Fore','Hind')):
                phase=TAU*t+(j+k)*math.pi+k*.40
                w=math.sin(phase)
                turn(leg+side,30*w*stride,0,0)
                turn(leg+'Shin'+side,23*max(0,-w)*stride,0,0)
        for i in range(5):
            stagger=math.sin(TAU*t+i*.93)
            turn('Neck'+str(i),(6 if walk else 3)*stagger+(28*hit if act else 0),stagger*(5 if act else 2),0)
            if act and f.act in {'Howl','Rear','Triple bite'}:turn('Neck'+str(i),-24*hit,stagger*8,0)
            turn('Muzzle'+str(i),(-13*stagger if act else 4*stagger),3*wave,0)
        turn('Tail',5*wave,11*wave if not walk else 18*wave)
        for s,side in ((-1,'L'),(1,'R')):turn('Wing'+side,0,0,s*(18+wave*(40 if act else 13)))
    if f.form in SEA:
        shift('Mantle',0,(.31*beat if f.form=='fish' and act else .045*beat),0)
        turn('Mantle',wave*(27 if f.form=='fish' and act else 4),wave*(15 if act else 5))
        turn('Tail',0,27*wave)
        for i in range(8):
            a=math.sin(TAU*t+i*.77); b=math.cos(TAU*t+i*.77)
            strength=1.8 if act else 1.15 if walk else .55
            turn('Arm'+str(i),18*a*strength,6*b,17*b*strength)
            turn('Curl'+str(i),20*b*strength,9*a,14*a*strength)
            turn('Jaw'+str(i),-20*a,14*b)
    if 'Spine' in m.rest:
        amp=(24*step if walk and not mount else 2.2)
        lean=(5.5 if walk else 1.5)+f.seed[9]/110
        if f.form in {'ragged','giant','apron'}:lean+=5
        turn('Spine',lean+2*beat,3*wave if walk else 1.5*wave,1.7*wave)
        shift('Spine',0,(.035*abs(wave) if walk else .01*beat),0)
        turn('Head',-lean*.57+1.8*swing,5*wave+3*(f.seed[8]/128-1),1.3*swing)
        for s,side in ((-1,'L'),(1,'R')):
            turn('Thigh'+side,s*amp*wave)
            turn('Knee'+side,19*max(0,-s*wave) if walk and not mount else 3)
            turn('Arm'+side,-s*amp*wave*.78-5,0,s*5)
            turn('Elbow'+side,-14-10*(1-s*wave) if walk else -15)
        # Grip and balance continue through locomotion. A merchant carries the tray level,
        # a porter under load leans forward, a guard plants the shield arm.
        if f.prop in {'jar','crate','tray','basket','bundle','sack','mortar','lyre','chest','cart','wool'}:
            for s,side in ((-1,'L'),(1,'R')):
                turn('Arm'+side,-24+wave*2,0,s*-6);turn('Elbow'+side,-52+wave*2)
            turn('Spine',lean+5,2*wave,3*wave)
        elif f.prop in {'spear','lance','javelin','staff','trident','bident','crook','banner','torch'}:
            turn('ArmR',-13+5*wave,0,7);turn('ElbowR',-19+4*wave)
        if mount:
            turn('Spine',lean+4*swing,2*wave);turn('ArmL',-35+5*wave,0,-4);turn('ElbowL',-35)
        if act:
            a=f.act; p=f.prop
            if p in {'hammer','axe','adze','chisel','mallet','cudgel','pick','sickle','sword','knife','rock','javelin','discus','sling'}:
                overhead=p in {'axe','mallet','hammer','adze','cudgel','pick','javelin','rock'}
                turn('Spine',lean-12*prep+19*hit,22*prep-32*hit,-7*prep)
                turn('ArmR',-55-85*prep+(44 if overhead else 2)*hit,24*hit,-22*prep+12*hit)
                turn('ElbowR',-63*prep-10);turn('ArmL',-12-32*hit,-15, -12)
            elif p in {'spear','lance','trident','bident','staff','crook','wand','switch','banner'}:
                turn('Spine',5+13*hit,-20*prep+27*hit)
                turn('ArmR',-22-62*hit,12*prep,9);turn('ElbowR',-28-26*prep+22*hit)
                turn('ArmL',-20-28*hit,0,-13)
            elif p in {'bow','moonbow'}:
                turn('Spine',8+5*hit,-33*hit)
                turn('ArmR',-55-40*hit,0,13);turn('ElbowR',-9)
                turn('ArmL',-65-18*hit,-28*hit,-6);turn('ElbowL',-15-83*hit,38*hit)
                turn('Head',-6,21*hit)
            elif p in {'basket','crate','sack','bundle','cart','roots','onions','sheaf','jar','pan','fish','net','grapes'}:
                lift=p in {'crate','sack','bundle','jar','grapes'}
                turn('Spine',6+25*(prep if lift else hit),12*hit,-5*hit)
                turn('ThighR',-21*prep);turn('KneeR',36*prep)
                for s,side in ((-1,'L'),(1,'R')):
                    turn('Arm'+side,-23-(59 if lift else 36)*hit,0,s*6);turn('Elbow'+side,-25-28*hit)
                if p=='jar':turn('ElbowR',-45-33*hit,0,38*hit)
            elif p in {'scroll','scales','tablet','seal','mortar','keys','pipes','lyre','helmet'}:
                turn('Head',10+12*hit,6*wave)
                turn('ArmR',-35-14*hit,0,5);turn('ElbowR',-46-16*wave)
                turn('ArmL',-34-10*wave,-8,-9);turn('ElbowL',-42-27*wave)
            else:
                turn('Spine',lean-9*hit,19*hit,3*wave)
                turn('ArmR',-21-(54+f.seed[10]/5)*hit,-12*wave,10+19*hit)
                turn('ElbowR',-17-30*hit);turn('ArmL',-14-30*beat,0,-8-18*hit)
                turn('Head',-5-9*hit,12*wave)
            if a in {'Frenzied dance','Pipe dance','Leaping cut','Bronze stomp'}:
                shift('Spine',0,.16*beat,0);turn('ThighR',-35*hit);turn('KneeR',39*hit);turn('Spine',6,22*wave,8*wave)
            if a in {'Cough','Turn to stone','Conceal pouch','Ask for alms'}:
                turn('Spine',10+26*hit);turn('ElbowR',-90*hit);turn('Head',18*hit)
        if hurt:
            turn('Spine',-23*hit,9*hit,8*hit);turn('ArmL',-44*hit);turn('ArmR',-28*hit)
        if power or arrive or leave:
            for s,side in ((-1,'L'),(1,'R')):
                turn('Arm'+side,-18-(38 if clip=='Bless' else 63)*hit,0,s*(12+34*hit))
                turn('Elbow'+side,-12-19*hit)
            turn('Spine',-7*hit,23*wave);turn('Head',-14*hit,8*wave)
        if down:
            turn('ThighL',-18*t);turn('KneeR',28*t);turn('ArmR',-26*t,0,42*t)
    if clip=='Carry':
        turn('Spine',11+2*beat,2*wave,3*wave)
        for sign,side in ((-1,'L'),(1,'R')):
            turn('Arm'+side,-23+wave*3,0,-sign*5);turn('Elbow'+side,-60-4*wave)
    elif clip=='Run':
        turn('Spine',16,5*wave);shift('Spine',0,.12*abs(wave),0)
        for sign,side in ((-1,'L'),(1,'R')):
            turn('Thigh'+side,sign*48*wave);turn('Knee'+side,60*max(0,-sign*wave))
            turn('Arm'+side,-sign*43*wave);turn('Elbow'+side,-62)
    elif clip=='Patrol':
        turn('Head',-4,34*wave);turn('ArmR',-27+3*wave);turn('ElbowR',-37)
    elif clip=='Swim':
        turn('Root',62,4*wave,7*wave);shift('Root',0,.19*beat,0)
        for sign,side in ((-1,'L'),(1,'R')):
            turn('Arm'+side,-69-53*sign*wave,0,sign*(23+17*beat))
            turn('Thigh'+side,18*sign*wave)
    elif clip in {'Douse flames','Unload catch','Milk herd','Shear fleece','Build low','Tend vines','Pick grapes','Tend olive trees'}:
        high=clip=='Tend olive trees'
        kneel=clip in {'Build low','Shear fleece','Milk herd','Pick grapes'}
        turn('Spine',-10*hit if high else 11+27*hit,(-12 if kneel else 12)*wave)
        for sign,side in ((-1,'L'),(1,'R')):
            turn('Arm'+side,-20-(108 if high else 59)*hit+8*sign*wave,0,9*sign)
            turn('Elbow'+side,-25-28*prep,4*sign*wave,(40*hit if clip=='Douse flames' else 0)*sign)
            if kneel:turn('Thigh'+side,-44*hit);turn('Knee'+side,67*hit)
        if kneel:shift('Spine',0,-.11*hit,0)
    elif clip=='Lie down':
        shift('Haunch',0,-.22*hit,0);turn('Haunch',4*beat,0,9*hit)
        for side in ('L','R'):
            for leg in ('Fore','Hind'):
                turn(leg+side,-49*hit);turn(leg+'Shin'+side,82*hit)
    elif clip in {'Defend','Close strike','Pounce','Counterattack'}:
        if 'Spine' in m.rest:
            turn('Spine',5+23*hit,(-30-8*step)*wave,-8*hit)
            turn('ArmR',-32-54*hit,-43*wave,9*wave);turn('ElbowR',-35-39*prep)
            turn('ArmL',-17-50*prep,14*wave,-25*prep)
            turn('ThighL',-22*hit);turn('KneeL',26*hit)
        if 'Haunch' in m.rest:
            turn('Haunch',-15*prep+22*hit,17*wave);shift('Haunch',0,.12*hit,.20*hit)
            for i in range(5):
                turn('Neck'+str(i),-19*prep+25*hit,30*math.sin(TAU*t+i))
            for side in ('L','R'):turn('Fore'+side,-31*prep+19*hit)
        if 'Mantle' in m.rest:
            turn('Mantle',14*hit,32*wave,-11*hit)
            for i in range(8):
                turn('Arm'+str(i),48*math.sin(TAU*t+i*.40),23*hit,27*prep)
                turn('Curl'+str(i),-38*hit,16*wave,12*prep)
    if f.prop == 'handcart' and clip in {'Pull cart','Walk','Set down cart'}:
        from handcart import cart_pose
        cart_pose(pose,clip,t)
    return pose

def make_clips(f,m):
    names=['Idle','Walk',f.act]
    if f.group=='Gods':names+=['Appear','Bless','Smite','Depart']
    if f.group in {'Heroes','Creatures','Soldiers','Animals'}:names+=['Recoil','Fall']
    if f.group=='Heroes':names+=['Celebrate']
    if f.group=='Citizens':names+=['Fall']
    extra={
        'superintendent':['Carry','Douse flames'], 'firefighter':['Carry'],
        'shepherd':['Shear fleece','Carry','Defend'],'goatherd':['Milk herd','Carry','Defend'],
        'grower':['Tend vines','Tend olive trees','Pick grapes'],
        'artisan':['Build low'],'urchin-collector':['Swim','Carry','Unload catch'],
        'hermes':['Run'],'hector':['Counterattack'],
        'rabble':['Close strike'],'greek-skirmisher':['Close strike'],
        'tower-sentry':['Patrol'],'wall-sentry':['Patrol','Close strike'],'watchman':['Defend']
    }
    if f.prop == 'handcart':names.append('Pull cart')
    names+=extra.get(f.id,[])
    if f.id in {'copper-miner','silver-miner','woodcutter','hunter','porter'}:names+=['Carry']
    if f.id in {'wolf','boar','sheep','shorn-sheep','goat'}:names+=['Lie down','Pounce' if f.id in {'wolf','boar'} else 'Defend']
    if f.group=='Creatures':names+=['Counterattack']
    for name in names:
        seconds={'Idle':2.5,'Walk':.88,'Recoil':.53,'Fall':1.05}.get(name,1.65)
        seconds*=.87+f.seed[11]/920
        frames=17 if name!='Idle' else 13
        result=[poses(f,m,name,i/(frames-1)) for i in range(frames)]
        if name=='Recoil' and 'Spine' not in m.rest:
            for i,p in enumerate(result):
                p['Root','rotation']=(-18*math.sin(math.pi*i/(frames-1)),0,5*math.sin(math.pi*i/(frames-1)))
        yield name,seconds,result
