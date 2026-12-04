"""Small rigged, vertex-painted sculptures. Authored Y-up with the face toward +Z."""
import json
import math
import struct
from pathlib import Path

TAU = 2 * math.pi
def plus(a,b): return tuple(x+y for x,y in zip(a,b))
def minus(a,b): return tuple(x-y for x,y in zip(a,b))
def times(a,x): return tuple(i*x for i in a)
def cross(a,b): return (a[1]*b[2]-a[2]*b[1],a[2]*b[0]-a[0]*b[2],a[0]*b[1]-a[1]*b[0])
def unit(v): return times(v,1/max(1e-10,math.sqrt(sum(x*x for x in v))))
def dye(hexcolor, factor):
    return tuple(int(max(0,min(255,round(int(hexcolor[i:i+2],16)*factor)))) for i in (0,2,4))+(255,)

class Sculpture:
    def __init__(self):
        self.bones=[]; self.rest={}; self.parents={}; self.current=None
        self.points=[]; self.normals=[]; self.colors=[]; self.joints=[]; self.weights=[]; self.faces=[]
    def bone(self,name,pos,parent=None):
        self.rest[name]=pos; self.parents[name]=parent; self.bones.append(name); self.use(name)
    def use(self,name):
        self.current=self.bones.index(name)
    def polygon(self,points,color,shade=1):
        normal=unit(cross(minus(points[1],points[0]),minus(points[2],points[0])))
        start=len(self.points)
        for p in points:
            self.points.append(p); self.normals.append(normal); self.colors.append(dye(color,shade))
            self.joints.append((self.current,0,0,0))
            self.weights.append((255,0,0,0))
        for i in range(1,len(points)-1): self.faces.extend([start,start+i,start+i+1])
    def lathe(self,center,rings,col,n=10,pleats=0):
        x,y,z=center; rows=[]
        for height,rx,rz,dz in rings:
            row=[]
            for i in range(n):
                a=TAU*(i+.5)/n; v=1-pleats*(i%2)
                row.append((x+rx*v*math.sin(a),y+height,z+dz+rz*v*math.cos(a)))
            rows.append(row)
        self.ring_surface(rows,col)
    def ring_surface(self,rows,col):
        n=len(rows[0])
        for lo,hi in zip(rows,rows[1:]):
            for i in range(n):
                k=(i+1)%n
                self.polygon([lo[i],lo[k],hi[k],hi[i]],col,1+.025*math.cos(i*2.3))
        self.polygon(rows[-1],col); self.polygon(list(reversed(rows[0])),col,.92)
    def oval(self,p,size,col,n=9):
        x,y,z=size
        self.lathe(p,[(y*h,x*r,z*r,0) for h,r in ((-1,.22),(-.76,.68),(-.26,.98),(.33,.96),(.8,.62),(1,.17))],col,n)
    def rod(self,a,b,r,s,col,n=7):
        axis=unit(minus(b,a)); u=unit(cross(axis,(1,0,0) if abs(axis[0])<.85 else (0,1,0))); v=cross(axis,u)
        ends=[]
        for p,rad in ((a,r),(b,s)):
            ends.append([plus(p,plus(times(u,rad*math.cos(TAU*i/n)),times(v,rad*math.sin(TAU*i/n)))) for i in range(n)])
        lo,hi=ends
        for i in range(n):
            k=(i+1)%n; self.polygon([lo[i],lo[k],hi[k],hi[i]],col)
        self.polygon(hi,col); self.polygon(list(reversed(lo)),col)
    def box(self,p,size,col):
        x,y,z=p; w,h,d=times(size,.5)
        self.lathe(p,[(-h,w*1.414,d*1.414,0),(h,w*1.414,d*1.414,0)],col,4)
    def line(self,points,r,col):
        for a,b in zip(points,points[1:]):self.rod(a,b,r,r,col,6)

def quaternion(pitch,yaw,roll):
    x,y,z=(math.radians(i)*.5 for i in (pitch,yaw,roll))
    a,b,c=math.sin(x),math.sin(y),math.sin(z); d,e,f=math.cos(x),math.cos(y),math.cos(z)
    return (a*e*f+d*b*c,d*b*f-a*e*c,d*e*c-a*b*f,d*e*f+a*b*c)

def save_glb(path,fig,m,clips):
    blob=bytearray(); views=[]; access=[]; nodes=[]
    def stream(rows,fmt,kind,component,normalize=False,bounds=False):
        rows=list(rows); pack=struct.Struct('<'+fmt); offset=len(blob)
        for row in rows: blob.extend(pack.pack(*row))
        v=len(views); views.append(dict(buffer=0,byteOffset=offset,byteLength=len(blob)-offset))
        blob.extend(bytes((-len(blob))%4))
        a=dict(bufferView=v,componentType=component,count=len(rows),type=kind)
        if normalize:a['normalized']=True
        if bounds:a.update(min=[min(x) for x in zip(*rows)],max=[max(x) for x in zip(*rows)])
        access.append(a);return len(access)-1
    pos=stream(m.points,'3f','VEC3',5126,bounds=True)
    norm=stream(m.normals,'3f','VEC3',5126)
    color=stream(m.colors,'4B','VEC4',5121,True)
    joints=stream(m.joints,'4B','VEC4',5121)
    weights=stream(m.weights,'4B','VEC4',5121,True)
    idx=stream([(i,) for i in m.faces],'H','SCALAR',5123)
    for bone in m.bones:
        parent=m.parents[bone]
        nodes.append(dict(name=bone,translation=minus(m.rest[bone],m.rest[parent]) if parent else m.rest[bone]))
    for i,bone in enumerate(m.bones):
        if m.parents[bone]:nodes[m.bones.index(m.parents[bone])].setdefault('children',[]).append(i)
    matrices=[(1,0,0,0,0,1,0,0,0,0,1,0,-x,-y,-z,1) for x,y,z in (m.rest[b] for b in m.bones)]
    bind=stream(matrices,'16f','MAT4',5126); anims=[]
    for name,seconds,poses in clips:
        samplers=[]; channels=[]
        frames=len(poses)
        clock=stream([(seconds*i/(frames-1),) for i in range(frames)],'f','SCALAR',5126,bounds=True)
        for b,bone in enumerate(m.bones):
            for prop in ('rotation','translation'):
                neutral=(0,0,0)
                raw=[p.get((bone,prop),neutral) for p in poses]
                if all(v==neutral for v in raw):continue
                rows=[quaternion(*v) for v in raw] if prop=='rotation' else [plus(nodes[b]['translation'],v) for v in raw]
                if prop=='rotation':
                    for i in range(1,len(rows)):
                        if sum(a*b for a,b in zip(rows[i-1],rows[i]))<0:rows[i]=times(rows[i],-1)
                out=stream(rows,'4f' if prop=='rotation' else '3f','VEC4' if prop=='rotation' else 'VEC3',5126)
                channels.append(dict(sampler=len(samplers),target=dict(node=b,path=prop)))
                samplers.append(dict(input=clock,output=out,interpolation='LINEAR'))
        assert channels, (fig.name,name)
        anims.append(dict(name=name,samplers=samplers,channels=channels))
    meshnode=len(nodes);nodes.append(dict(name='Figure',mesh=0,skin=0))
    # In glTF RGB vertex colors are linear. The Unity importer converts these painted sRGB swatches separately.
    # Store linear colors in a normalized byte stream for standard viewers.
    cstart=views[access[color]['bufferView']]['byteOffset']
    for i,c in enumerate(m.colors):
        for j in range(3):
            v=c[j]/255
            blob[cstart+4*i+j]=round(255*(v/12.92 if v<=.04045 else ((v+.055)/1.055)**2.4))
    data=dict(asset=dict(version='2.0',generator='Aegean Cities figure workshop'),scene=0,scenes=[dict(nodes=[0,meshnode])],
              nodes=nodes,skins=[dict(joints=list(range(meshnode)),skeleton=0,inverseBindMatrices=bind)],
              meshes=[dict(primitives=[dict(attributes=dict(POSITION=pos,NORMAL=norm,COLOR_0=color,JOINTS_0=joints,WEIGHTS_0=weights),indices=idx,material=0)])],
              materials=[dict(pbrMetallicRoughness=dict(metallicFactor=0,roughnessFactor=.85))],
              animations=anims,bufferViews=views,accessors=access,buffers=[dict(byteLength=len(blob))])
    header=json.dumps(data,separators=(',',':')).encode();header+=b' '*((-len(header))%4)
    path.write_bytes(struct.pack('<4sIIII',b'glTF',2,28+len(header)+len(blob),len(header),0x4e4f534a)+header+struct.pack('<II',len(blob),0x004e4942)+blob)
