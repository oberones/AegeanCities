using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using Object=UnityEngine.Object;

public partial class CityView {
    readonly Dictionary<CitySimulation.Walker,CharacterFigure> people=new Dictionary<CitySimulation.Walker,CharacterFigure>();
    readonly Dictionary<HouseholdJourney,CharacterFigure> incoming = new Dictionary<HouseholdJourney,CharacterFigure>();
    readonly HashSet<HouseholdJourney> retiredCarts = new HashSet<HouseholdJourney>();
    readonly Dictionary<Site,CharacterFigure> livestock=new Dictionary<Site,CharacterFigure>();
    readonly Dictionary<(Company,int),CharacterFigure> forces=new Dictionary<(Company,int),CharacterFigure>();
    readonly HashSet<(Company,int)> retiredForces=new HashSet<(Company,int)>();
    CharacterFigure visitor;
    LineRenderer selectionRing;
    float visitStart;
    string visitAction;

    public void Visit(string id,Site site,string action,float time){
        visitor?.Remove();visitor=new CharacterFigure(CityCharacters.Get(id),root.transform,.66f,site);
        var gate=sim.Gate(site);
        int x=gate.x>=0?gate.x:site.x,z=gate.x>=0?gate.y:site.z;
        visitor.transform.position=new Vector3(x,sim.land.Y(x,z)+.04f,z);
        visitor.Face(new Vector2(1,-1));visitStart=time;visitAction=string.IsNullOrEmpty(action)?visitor.design.action:action;

    }
    public void MovePeople(float time){
        foreach(var w in people.Keys.Where(w=>!sim.walkers.Contains(w)).ToArray()){
            people[w].Remove();people.Remove(w);
        }
        foreach(var w in sim.walkers){
            if(!people.TryGetValue(w,out var figure)){
                figure=new CharacterFigure(CityCharacters.Worker(w.source),root.transform,.46f,w.source,walker:w);
                people.Add(w,figure);
            }
            Vector2 heading=w.next-w.pos;
            Vector2 position=Vector2.Lerp(w.pos,w.next,w.phase);
            figure.transform.position=new Vector3(position.x,sim.land.Y(w.pos.x,w.pos.y)+.035f,position.y);
            figure.Face(heading);
            figure.Pose(heading==Vector2.zero?figure.design.action:"Walk",time,w.source.x*.19f+w.source.z*.07f);
            if(w.service>0&&heading!=Vector2.zero)figure.Serve(1-w.service);
        }
        foreach(var pair in livestock){
            var f=pair.Value;f.Pose(f.design.action,time,pair.Key.x*.28f);
        }
        DrawHouseholds();
        DrawEpisodeTravelers(time);
        DrawEpisodeSites();
        if(visitor!=null){
            float elapsed=time-visitStart;
            if(elapsed>=5){visitor.Remove();visitor=null;}
            else visitor.Pose(visitAction,time);
        }
    }
    readonly Dictionary<string,CharacterFigure> episodeTravelers = new Dictionary<string,CharacterFigure>();
    void DrawEpisodeTravelers(float time) {
        if (sim.Start.episode == null) return;
        foreach (var order in sim.data.run.active.orders) {
            int tile=order.Cell, next=order.route[Math.Min(order.index+1,order.route.Count-1)];
            var a=new Vector3(tile%sim.land.width,sim.land.height[tile]+.06f,tile/sim.land.width);
            var b=new Vector3(next%sim.land.width,sim.land.height[next]+.06f,next/sim.land.width);
            var position=Vector3.Lerp(a,b,(float)order.travelTicks/order.ticksPerCell);
            if (order.mode=="water") {
                DrawStoryProp("voyage-"+order.id,"boat",order.phase!="delivered",position,b-a);
                continue;
            }
            if (order.phase=="delivered" && order.actor!="millers" && order.actor!="keepers") {
                if (episodeTravelers.TryGetValue(order.id,out var retired)) { retired.Remove(); episodeTravelers.Remove(order.id); }
                continue;
            }
            if (!episodeTravelers.TryGetValue(order.id,out var figure)) {
                var design=CityCharacters.Get(order.id=="pack-grain" || order.id=="last-cart" || order.id=="inheritance" ? "moving-household" : "worker");
                episodeTravelers[order.id]=figure=new CharacterFigure(design,root.transform,.5f);
            }
            figure.transform.position=position;
            figure.Face(new Vector2(b.x-a.x,b.z-a.z));
            figure.Pose(order.phase=="traveling" ? "Walk" : figure.design.action,time);
        }
    }
    void DrawHouseholds() {
        retiredCarts.UnionWith(incoming.Keys);
        foreach (var trip in sim.data.households) {
            var pos = trip.Position(sim.land.width);
            float y = Mathf.Lerp(sim.land.height[trip.Cell],sim.land.height[trip.Next],trip.phase);
            var world = new Vector3(pos.x,y+.05f,pos.y);
            var screen = camera.WorldToViewportPoint(world);
            if (screen.x < -.08f || screen.y < -.08f || screen.x > 1.08f || screen.y > 1.08f) continue;
            retiredCarts.Remove(trip);
            if (!incoming.TryGetValue(trip,out var figure)) {
                figure = new CharacterFigure(CityCharacters.Get("moving-household"),root.transform,.46f,sim.At(trip.homeX,trip.homeZ));
                incoming.Add(trip,figure);
            }
            figure.transform.position = world;
            figure.Face(new Vector2(trip.facingX,trip.facingZ));
            figure.PoseJourney(trip);
        }
        foreach (var trip in retiredCarts) { incoming[trip].Remove(); incoming.Remove(trip); }
        retiredCarts.Clear();
    }


    void SyncLivestock(){
        foreach(var site in livestock.Keys.Where(s=>!sites.ContainsKey(s)).ToArray()){
            livestock[site].Remove();livestock.Remove(site);
        }
        foreach(var site in sites.Keys){
            if((site.key!="pasture"&&site.key!="goat")||livestock.ContainsKey(site))continue;
            var f=new CharacterFigure(CityCharacters.Worker(site),root.transform,.62f,site);
            f.transform.position=sites[site].transform.position+Vector3.up*.09f;
            f.transform.rotation=Quaternion.Euler(0,(site.x*37+site.z*11)%360,0);
            livestock.Add(site,f);
        }
    }
    public void DrawCompanies(float time){
        retiredForces.UnionWith(forces.Keys);
        void Unit(Company company,float x,float z,int slot,string id,bool march,bool fight,Vector2 heading){
            var key=(company,slot);
            if(!forces.TryGetValue(key,out var f)){
                f=new CharacterFigure(CityCharacters.Get(id),root.transform,.51f,null,company,slot);
                forces.Add(key,f);
            }
            retiredForces.Remove(key);
            x+=(slot%4)*.34f;z+=(slot/4)*.37f;
            f.transform.position=new Vector3(x,sim.land.Y(Mathf.RoundToInt(x),Mathf.RoundToInt(z))+.04f,z);
            f.Face(heading);
            f.Pose(fight?f.design.action:march?"Walk":"Idle",time,slot*.13f);
        }
        foreach(var u in sim.data.companies){
            string id=u.kind=="Horseman"?"horseman":u.kind=="Rabble"?"rabble":"hoplite";
            if(sim.Adventure!=null)id=u.affiliation=="arcadian"?sim.Adventure.allyFigure:sim.Adventure.localFigure;
            int count=Mathf.Min(8,Mathf.CeilToInt((float)u.hp/sim.figures[u.kind].hp));
            for(int n=0;n<count;n++)Unit(u,u.x,u.z,n,id,u.marching,u.engaged,u.heading);
        }
        if(sim.data.raiders>0&&sim.data.invaderPlaced){
            int count=Mathf.Min(12,Mathf.CeilToInt((float)sim.data.enemyHp/sim.figures["Raider"].hp));
            for(int n=0;n<count;n++)Unit(null,sim.data.invaderX,sim.data.invaderZ,n,sim.Adventure?.hostileFigure??"greek-hoplite",sim.invaderMarching,sim.invaderAttacking,sim.invaderHeading);
        }
        foreach(var key in retiredForces){forces[key].Remove();forces.Remove(key);}
        retiredForces.Clear();
    }

    public CharacterFigure PickCharacter(Vector2 screen,float paddingPixels){
        Ray ray=camera.ScreenPointToRay(screen);
        float padding=paddingPixels*2*camera.orthographicSize/camera.pixelHeight;
        CharacterFigure best=null;
        bool bestDirect=false;
        float nearest=float.PositiveInfinity;
        void Consider(CharacterFigure figure){
            if(figure==null||!figure.Present)return;
            var t=figure.transform;
            var localRay=new Ray(t.InverseTransformPoint(ray.origin),t.InverseTransformDirection(ray.direction));
            var bounds=figure.modelBounds;
            bool direct=bounds.IntersectRay(localRay,out float distance);
            if(!direct){
                if(bestDirect)return;
                bounds.Expand(2*padding/t.lossyScale.x);
                if(!bounds.IntersectRay(localRay,out distance))return;
            }
            distance*=t.lossyScale.x;
            if(direct==bestDirect&&distance>=nearest)return;
            nearest=distance;best=figure;bestDirect=direct;
        }
        foreach(var figure in people.Values)Consider(figure);
        foreach(var figure in incoming.Values)Consider(figure);
        foreach(var figure in livestock.Values)Consider(figure);
        foreach(var figure in forces.Values)Consider(figure);
        Consider(visitor);
        if(best!=null){
            Physics.SyncTransforms();
            if(Physics.Raycast(ray,nearest,1<<SiteLayer))return null;
        }
        return best;
    }

    public void MarkCharacter(CharacterFigure figure){
        if(figure==null){
            if(selectionRing!=null)selectionRing.enabled=false;
            return;
        }
        if(selectionRing==null){
            var go=new GameObject("Selected character");
            go.transform.SetParent(root.transform,false);
            selectionRing=go.AddComponent<LineRenderer>();
            selectionRing.sharedMaterial=lineMaterial;
            selectionRing.startColor=selectionRing.endColor=Paint("ffde87");
            selectionRing.useWorldSpace=false;selectionRing.loop=true;selectionRing.positionCount=32;
            for(int i=0;i<selectionRing.positionCount;i++){
                float angle=i*Mathf.PI*2/selectionRing.positionCount;
                selectionRing.SetPosition(i,new Vector3(Mathf.Cos(angle),0,Mathf.Sin(angle)));
            }
        }
        selectionRing.enabled=true;
        var extents=figure.modelBounds.extents;
        float radius=Mathf.Max(.31f,Mathf.Max(extents.x,extents.z)*figure.transform.lossyScale.x+.09f);
        selectionRing.transform.position=figure.transform.position+Vector3.up*.055f;
        selectionRing.transform.localScale=Vector3.one*radius;
        selectionRing.widthMultiplier=Mathf.Max(.035f,zoom*.004f)/radius;
    }

    Material portraitMaterial;Camera previewCamera;CharacterFigure previewFigure;RenderTexture previewImage;
    public RenderTexture ShowCharacter(CharacterDesign design,string motion,float angle,float time,CharacterFigure subject=null){
        if(previewCamera==null){
            portraitMaterial=new Material(Resources.Load<Shader>("CharacterPortrait"));
            previewCamera=new GameObject("Character portrait camera").AddComponent<Camera>();
            previewCamera.transform.SetParent(root.transform,false);previewCamera.enabled=false;
            previewCamera.cullingMask=1<<9;previewCamera.orthographic=true;previewCamera.clearFlags=CameraClearFlags.SolidColor;
            previewCamera.backgroundColor=Paint("e4dbc2");previewCamera.nearClipPlane=.05f;previewCamera.farClipPlane=20;
            previewImage=new RenderTexture(680,520,16){antiAliasing=4};previewImage.Create();previewCamera.targetTexture=previewImage;
        }
        if(previewFigure==null||previewFigure.design!=design){
            previewFigure?.Remove();previewFigure=new CharacterFigure(design,root.transform,1);
            previewFigure.gameObject.layer=9;previewFigure.transform.position=new Vector3(450,0,450);
            var skin=previewFigure.gameObject.GetComponent<SkinnedMeshRenderer>();
            skin.updateWhenOffscreen=true;skin.forceMatrixRecalculationPerRender=true;
            skin.sharedMaterial=portraitMaterial;
        }
        if(subject==null)previewFigure.Pose(motion,time);else previewFigure.CopyPoseFrom(subject);
        var bounds=previewFigure.modelBounds;
        var focus=previewFigure.transform.position+bounds.center;
        previewCamera.orthographicSize=Mathf.Max(.64f,bounds.extents.y*1.23f,Mathf.Max(bounds.extents.x,bounds.extents.z)*1.1f);
        previewCamera.transform.rotation=Quaternion.Euler(12,angle,0);
        previewCamera.transform.position=focus-previewCamera.transform.forward*5;
        previewCamera.Render();return previewImage;
    }
    public void CloseCharacterPreview(){
        if(previewCamera==null)return;
        previewFigure.Remove();previewFigure=null;previewCamera.targetTexture=null;Object.Destroy(portraitMaterial);
        previewImage.Release();Object.Destroy(previewImage);Object.Destroy(previewCamera.gameObject);previewCamera=null;
    }
}
