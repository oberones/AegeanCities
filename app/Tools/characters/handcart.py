"""A family's two-wheeled handcart. The bed tips around the axle when the shafts are lowered."""
import math
from mesh import TAU

def household_cart(m):
    axle_z = -1.18
    m.bone('Cart', (0,.34,axle_z), 'Root')
    for i in range(5):
        m.box(((i-2)*.135,.46,axle_z),(.13,.065,.97),'a47e56')
    for side in (-1,1):
        x=side*.34
        m.rod((x,.43,-1.69),(side*.25,.81,-.08),.047,.033,'825b3f')
        for z in (-1.60,-.79):
            m.rod((x,.43,z),(x,.76,z),.032,.029,'79583f')
        m.box((x,.64,axle_z),(.052,.13,.93),'ae875d')
    m.box((0,.62,-1.64),(.68,.17,.05),'97734e')
    m.rod((-.45,.34,axle_z),(.45,.34,axle_z),.053,.053,'6d513c')
    # A tied bedroll, a deep wicker basket and an earthenware jar stand above the sides.
    m.rod((-.34,.86,-1.48),(.31,.86,-1.48),.16,.16,'d2ba91',10)
    for x in (-.23,.18):
        m.rod((x,.86,-1.48),(x+.033,.86,-1.48),.167,.167,'84674a',10)
    m.lathe((-.13,.49,-.99),[(0,.14,.14,0),(.25,.19,.18,0),(.34,.20,.19,0)],'b18a53',10)
    for h in (.12,.23,.33):
        m.lathe((-.13,.49+h,-.99),[(0,.158+h*.13,.15+h*.12,0),(.025,.16+h*.13,.155+h*.12,0)],'d4ae72',10)
    m.oval((-.14,.85,-.99),(.17,.105,.16),'778b76')
    m.lathe((.19,.50,-1.05),[(0,.08,.08,0),(.09,.126,.123,0),(.26,.134,.13,0),
                              (.34,.066,.066,0),(.39,.065,.065,0),(.41,.081,.08,0)],'bc734d',10)
    m.oval((.19,.908,-1.05),(.058,.008,.057),'634a3a')
    for sign,side in ((-1,'L'),(1,'R')):
        x=sign*.405
        m.bone('Wheel'+side,(x,.34,axle_z),'Root')
        rim=[(x,.34+.315*math.cos(i*TAU/14),axle_z+.315*math.sin(i*TAU/14)) for i in range(14)]
        for i,p in enumerate(rim):
            m.rod(p,rim[(i+1)%len(rim)],.027,.027,'6e533d',6)
        for i in range(6):
            a=i*TAU/6
            m.rod((x,.34,axle_z),(x,.34+.304*math.cos(a),axle_z+.304*math.sin(a)),.023,.018,'b18a5e',6)
        m.rod((x-.06,.34,axle_z),(x+.06,.34,axle_z),.063,.063,'94744e',8)

def cart_pose(pose, clip, t):
    walking=clip in ('Walk','Pull cart')
    lowering=min(1,t*1.5) if clip=='Set down cart' else 0
    lowering=lowering*lowering*(3-2*lowering)
    stride=math.sin(TAU*t*2) if walking else 0
    bob=abs(stride)
    pose['Spine','rotation']=(13+lowering*15,0,1.5*stride)
    pose['Spine','translation']=(0,.015*bob-.255*lowering,0)
    pose['Head','rotation']=(-9+lowering*13,0,0)
    pose['Cart','rotation']=(12*lowering+.6*bob,0,0)
    for s,side in ((-1,'L'),(1,'R')):
        pose['Thigh'+side,'rotation']=(s*27*stride-14-30*lowering,0,0)
        pose['Knee'+side,'rotation']=(28*max(0,-s*stride)+43*lowering,0,0)
        pose['Arm'+side,'rotation']=(25-14*lowering+.8*stride,0,s*4)
        pose['Elbow'+side,'rotation']=(-12-5*lowering,0,0)
        if walking:pose['Wheel'+side,'rotation']=(360*t,0,0)
