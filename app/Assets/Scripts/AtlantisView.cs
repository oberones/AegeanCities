using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public partial class CityView {
    // The workshop scene arranges meshes for editing. In play we use their local pivots.
    static Dictionary<string,Mesh> islandModels;
    internal static Mesh IslandModel(string name) {
        if(islandModels==null)
            islandModels=Resources.Load<GameObject>("Buildings/Atlantis").GetComponentsInChildren<MeshFilter>()
                .ToDictionary(f=>f.name,f=>f.sharedMesh);
        return islandModels.TryGetValue(name,out var mesh)?mesh:null;
    }
    readonly HashSet<Transform> lastCast=new HashSet<Transform>();
    readonly Dictionary<string,Transform> cast=new Dictionary<string,Transform>();
    Transform Actor(string slot,string meshName,Vector3 where,float yaw,float size) {
        string id=slot+"/"+meshName;
        if(!cast.TryGetValue(id,out var tr)) {
            var mesh=IslandModel(meshName);
            if(mesh==null)throw new System.InvalidOperationException("Missing island model "+meshName);
            tr=Shape(id,mesh,stone,root.transform).transform;
            cast.Add(id,tr);
            if(IslandModel(meshName+"Arm")!=null) {
                for(int side=-1;side<=1;side+=2) {
                    string armName=side<0?meshName+"Arm":meshName=="Talos"?"TalosFreeArm":"FreeArm";
                    var arm=Shape("Arm",IslandModel(armName),stone,tr).transform;
                    arm.localPosition=new Vector3(.28f*side,1.26f,0);
                    var leg=Shape("Leg",IslandModel("Stride"),stone,tr).transform;
                    leg.localPosition=new Vector3(.129f*side,.75f,0);
                }
            }
            if(meshName=="Kraken" || meshName=="Scylla")for(int i=0;i<8;i++)
                Shape("Tendril",IslandModel("Tendril"),stone,tr);
        }
        lastCast.Remove(tr);
        if(!tr.gameObject.activeSelf)tr.gameObject.SetActive(true);
        tr.position=where;
        tr.rotation=Quaternion.Euler(0,yaw,0);
        tr.localScale=Vector3.one*size;
        return tr;
    }
    int special=-1;
    float specialUntil;
    Vector2 specialPlace;
    public void Blessing(int patron,Site site,float time) {
        if(patron<12)Visit(CitySimulation.Gods[patron].ToLowerInvariant(),site,"Bless",time);
        special=patron;
        specialUntil=time+6;
        specialPlace=site.Center;
    }
    void Hero(string slot,string who,Vector3 at,float yaw,float time,float size,bool battle=false) {
        var tr=Actor(slot,who,at,yaw,size);
        float wave=Mathf.Sin(time*(battle?9:6));
        for(int i=0;i<4;i++) {
            bool arm=i%2==0;
            float angle=wave*(i<2?1:-1)*(arm?-26:27);
            if(arm && battle)angle=62+wave*46;
            if(who=="Atlas" && arm)angle=162;
            tr.GetChild(i).localRotation=Quaternion.Euler(angle,0,0);
        }
    }
    void Beast(string key,Vector3 pos,float time,float size,string slot="Beast") {
        var tr=Actor(slot,key,pos,Mathf.Sin(time)*25,size);
        tr.rotation*=Quaternion.Euler(6*Mathf.Sin(time*3),0,5*Mathf.Cos(time*2));
        for(int j=0;j<tr.childCount;j++)
            tr.GetChild(j).localRotation=Quaternion.Euler(0,j*45,20*Mathf.Sin(time*3+j));
    }
    void DrawLegends(float time) {
        foreach(var item in cast.Values)if(item.gameObject.activeSelf)lastCast.Add(item);
        StageLegends(time);
        foreach(var old in lastCast)old.gameObject.SetActive(false);
        lastCast.Clear();
    }
    void StageLegends(float time) {
        var a=sim.Saga;
        if(a!=null && a.Flood) {
            for(int j=0;j<a.ruins.Count;j++) {
                var p=a.ruins[j];
                string model=p.y==2?"SunkenTemple":p.y==1?"BrokenQuay":"BrokenCrossing";
                Actor("wreck"+j,model,new Vector3(p.x,-.08f,p.z),j*43,1);
            }
        }
        if(a!=null && !a.ended) {
            float t=a.heroLength>0?1-(float)a.heroTime/a.heroLength:0;
            bool fight=t>.38f && t<.65f;
            float travel=Mathf.Clamp01(Mathf.Min(t,1-t)*2.6f);
            if(sim.Chimera)Beast("Chimera",new Vector3(35+Mathf.Sin(time*2)*(fight?.21f:1),0,28),time,1.24f);
            if(sim.SeaBlocked && t<1)Beast("Scylla",new Vector3(37.9f,0,7.6f+Mathf.Sin(time)*.4f),time,1.24f);
            if(a.heroTime>0) {
                bool sea=a.chapter==6;
                Vector3 point=new Vector3(35,0,Mathf.Lerp(20,a.chapter==12?27:sea?7:13,travel));
                if(sea && point.z<12) {
                    Actor("escort","Trireme",point,0,1.18f);
                    point.y=.55f;
                }
                if(fight)point+=new Vector3(.16f*Mathf.Sin(9*time),.05f*Mathf.Abs(Mathf.Sin(time*9)),0);
                Hero("quest",a.hero,point,fight?(sea?90:0):t>.6f?180:0,time,.85f,fight);
            }
            if(a.Flood) {
                float z=sim.Shoreline;
                Actor("siege","Trireme",new Vector3(40,0,z-3),180,1.45f);
                Hero("judgment","Odysseus",new Vector3(40,.65f,z-3.7f),180,time,.86f,true);
                if(a.aboard>0) {
                    float pct=1-a.mission/270f;
                    for(int i=0;i<3;i++) {
                        float road=Mathf.Lerp(20,z+1,Mathf.Clamp01(pct*2));
                        Hero("escort"+i,new[]{"Jason","Atalanta","Perseus"}[i],
                            new Vector3(35+Mathf.Lerp((a.taskChoice==0?-1:1)*(3+i),0,Mathf.Clamp01(pct*4)),.1f,road+i*.55f),0,time,.59f);
                    }
                    for(int j=0;j<Mathf.Min(5,sim.RescueShips);j++)
                        Actor("sail"+j,"Trireme",new Vector3(35-j*1.5f,0,z-2-Mathf.Max(0,pct-.42f)*14),0,1);
                }
            }
        }
        if(a!=null && (a.Flood || a.ended))return;
        if(special>=0 && time<specialUntil && (special>=12 || special==9))
            Hero("blessing",special==12?"Hera":special==13?"Atlas":"Talos",
                new Vector3(specialPlace.x,0,specialPlace.y-2.5f),0,time,1.1f);
        if(sim.HasTemple(1)) {
            var shore=sim.data.sites.FirstOrDefault(s=>s.key=="fish" || s.key=="wharf");
            if(shore!=null) {
                var water=sim.Perimeter(shore).FirstOrDefault(p=>sim.land.Get(p.x,p.y)==Land.Water);
                if(sim.land.Get(water.x,water.y)==Land.Water)
                    Beast("Kraken",new Vector3(water.x+Mathf.Sin(time)*.36f,-.21f,water.y),time,.8f);
            }
        }
        foreach(var s in sim.data.sites) {
            if(s.workers<=0 || s.key!="god11" && s.key!="god5" && s.key!="god4")continue;
            var gate=sim.Gate(s);
            var pos=new Vector3(gate.x+Mathf.Sin(time)*.4f,.08f,gate.y);
            if(s.key=="god11")Beast("Cerberus",pos,time,.7f);
            if(s.key=="god5")Beast("Dragon",pos+Vector3.up*1.6f,time,.7f);
            if(s.key!="god11")Hero(s.key,s.key=="god4"?"Amazon":"Sparti",pos,0,time,.53f,true);
        }
    }
}
