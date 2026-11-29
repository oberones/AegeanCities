using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using Object=UnityEngine.Object;

public partial class CityView {
    readonly Dictionary<CitySimulation.Walker,CharacterFigure> people=new Dictionary<CitySimulation.Walker,CharacterFigure>();
    readonly Dictionary<Site,CharacterFigure> livestock=new Dictionary<Site,CharacterFigure>();
    readonly List<CharacterFigure> forces=new List<CharacterFigure>();
    CharacterFigure visitor,monster;
    float defeatedAt;
    float visitStart;
    string visitAction;

    public void Visit(string id,Site site,string action,float time){
        visitor?.Remove();visitor=new CharacterFigure(CityCharacters.Get(id),root.transform,.66f);
        var gate=sim.Gate(site);
        int x=gate.x>=0?gate.x:site.x,z=gate.x>=0?gate.y:site.z;
        visitor.transform.position=new Vector3(x,sim.land.Y(x,z)+.04f,z);
        visitor.Face(new Vector2(1,-1));visitStart=time;visitAction=string.IsNullOrEmpty(action)?visitor.design.action:action;
        if(monster!=null&&string.IsNullOrEmpty(action)){
            visitor.transform.position=monster.transform.position+new Vector3(-.62f,0,.31f);
            visitor.Face(new Vector2(.62f,-.31f));monster.Face(new Vector2(-.62f,.31f));
        }
    }
    public void MovePeople(float time){
        foreach(var w in people.Keys.Where(w=>!sim.walkers.Contains(w)).ToArray()){
            people[w].Remove();people.Remove(w);
        }
        foreach(var w in sim.walkers){
            if(!people.TryGetValue(w,out var figure)){
                figure=new CharacterFigure(CityCharacters.Worker(w.source),root.transform,.46f);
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
        DrawMonster(time);
        if(visitor!=null){
            float elapsed=time-visitStart;
            if(elapsed>=5){visitor.Remove();visitor=null;}
            else visitor.Pose(visitAction,time);
        }
    }
    void DrawMonster(float time){
        if(sim.data.monster<=0){
            if(monster==null)return;
            if(defeatedAt<0)defeatedAt=time;
            monster.Pose("Fall",time,0,false);
            if(time-defeatedAt>1.5f){monster.Remove();monster=null;}
            return;
        }
        string id=sim.data.monsterFigure;
        if(string.IsNullOrEmpty(id))id=sim.data.monsterFigure=sim.EpisodeFigure(26);
        if(string.IsNullOrEmpty(id))return;
        if(monster==null||monster.design.id!=id){
            monster?.Remove();monster=new CharacterFigure(CityCharacters.Get(id),root.transform,.86f);
            var target=sim.data.sites.FirstOrDefault(s=>s.key=="palace")??sim.data.sites.FirstOrDefault(s=>s.key=="house");
            var at=target==null?Vector2Int.RoundToInt(center):sim.Gate(target);
            if(at.x<0)at=new Vector2Int(target.x,target.z);
            monster.transform.position=new Vector3(at.x,sim.land.Y(at.x,at.y)+.07f,at.y);
            monster.Face(new Vector2(1,-1));
        }
        defeatedAt=-1;monster.Pose(time%8<4?"Idle":monster.design.action,time);
    }
    void SyncLivestock(){
        foreach(var site in livestock.Keys.Where(s=>!sites.ContainsKey(s)).ToArray()){
            livestock[site].Remove();livestock.Remove(site);
        }
        foreach(var site in sites.Keys){
            if((site.key!="pasture"&&site.key!="goat")||livestock.ContainsKey(site))continue;
            var f=new CharacterFigure(CityCharacters.Worker(site),root.transform,.62f);
            f.transform.position=sites[site].transform.position+Vector3.up*.09f;
            f.transform.rotation=Quaternion.Euler(0,(site.x*37+site.z*11)%360,0);
            livestock.Add(site,f);
        }
    }
    public void DrawCompanies(float time){
        int used=0;
        void Unit(float x,float z,int slot,string id,bool march,bool fight,Vector2 heading){
            var design=CityCharacters.Get(id);
            CharacterFigure f=used<forces.Count?forces[used]:null;
            if(f==null||f.design!=design){
                f?.Remove();f=new CharacterFigure(design,root.transform,.51f);
                if(used==forces.Count)forces.Add(f);else forces[used]=f;
            }
            used++;f.gameObject.SetActive(true);
            x+=(slot%4)*.34f;z+=(slot/4)*.37f;
            f.transform.position=new Vector3(x,sim.land.Y(Mathf.RoundToInt(x),Mathf.RoundToInt(z))+.04f,z);
            f.Face(heading);
            f.Pose(fight?design.action:march?"Walk":"Idle",time,slot*.13f);
        }
        foreach(var u in sim.data.companies){
            string id=u.kind=="Horseman"?"horseman":u.kind=="Rabble"?"rabble":"hoplite";
            int count=Mathf.Min(8,Mathf.CeilToInt((float)u.hp/sim.figures[u.kind].hp));
            for(int n=0;n<count;n++)Unit(u.x,u.z,n,id,u.marching,u.engaged,u.heading);
        }
        if(sim.data.raiders>0&&sim.data.invaderPlaced){
            int count=Mathf.Min(12,Mathf.CeilToInt((float)sim.data.enemyHp/sim.figures["Non Player Greek Hoplite"].hp));
            for(int n=0;n<count;n++)Unit(sim.data.invaderX,sim.data.invaderZ,n,"greek-hoplite",sim.invaderMarching,sim.invaderAttacking,sim.invaderHeading);
        }
        for(int i=used;i<forces.Count;i++)forces[i].gameObject.SetActive(false);
    }

    Material portraitMaterial;Camera previewCamera;CharacterFigure previewFigure;RenderTexture previewImage;
    public RenderTexture ShowCharacter(CharacterDesign design,string motion,float angle,float time){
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
        previewFigure.Pose(motion,time);
        var bounds=previewFigure.gameObject.GetComponent<SkinnedMeshRenderer>().sharedMesh.bounds;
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
