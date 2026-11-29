using System;
using System.Collections.Generic;
using UnityEngine;
using Object=UnityEngine.Object;

[Serializable] public class CharacterDesign {
    public string id,name,group,action;
    public string[] sites,clips;
    [NonSerialized] GameObject prefab;
    public GameObject Prefab {
        get {
            if(prefab==null)prefab=Resources.Load<GameObject>("Characters/"+id);
            if(prefab==null)throw new InvalidOperationException("Missing character model: "+id);
            return prefab;
        }
    }
}
public static class CityCharacters {
    [Serializable] class Catalog { public CharacterDesign[] figures; }
    public static readonly CharacterDesign[] All;
    static readonly Dictionary<string,CharacterDesign> designs=new Dictionary<string,CharacterDesign>();
    static readonly Dictionary<string,CharacterDesign> workplaces=new Dictionary<string,CharacterDesign>();
    static CityCharacters(){
        All=JsonUtility.FromJson<Catalog>(Resources.Load<TextAsset>("Characters/Cast").text).figures;
        foreach(var figure in All){
            designs.Add(figure.id,figure);
            foreach(var site in figure.sites)workplaces.Add(site,figure);
        }
    }
    public static CharacterDesign Get(string id)=>designs[id];
    public static string Slayer(string id){
        switch(id){
            case "cyclops":case "scylla":return "odysseus";
            case "kraken":case "medusa":return "perseus";
            case "calydonian-boar":case "minotaur":return "theseus";
            case "talos":case "dragon":return "jason";
            case "hector":case "maenad":return "achilles";
            case "hydra":case "cerberus":return "heracles";
            default:return null;
        }
    }
    public static CharacterDesign Worker(Site site){
        if(CitySimulation.IsSanctuary(site.key))return Get("priest");
        if(workplaces.TryGetValue(site.key,out var figure))return figure;
        return Get("worker");
    }
}

public class CharacterFigure {
    public readonly CharacterDesign design;
    public readonly GameObject gameObject;
    public Transform transform=>gameObject.transform;
    readonly Animation animation;
    readonly Transform[] joints;
    readonly Vector3[] rest;
    readonly Transform[] walkingBones;
    readonly Vector3[] walkPositions;
    readonly Quaternion[] walkRotations;
    readonly AnimationClip serviceClip;
    string current;
    AnimationClip clip;
    float started,lastSample=-1;
    public CharacterFigure(CharacterDesign d,Transform parent,float scale){
        design=d;gameObject=Object.Instantiate(d.Prefab,parent,false);
        gameObject.name=d.name;transform.localScale=Vector3.one*scale;
        animation=gameObject.GetComponent<Animation>();
        joints=gameObject.GetComponent<SkinnedMeshRenderer>().bones;
        rest=Array.ConvertAll(joints,b=>b.localPosition);
        walkingBones=Array.FindAll(joints,b=>b.name=="Spine"||b.name=="Root"||b.name.StartsWith("Thigh")||b.name.StartsWith("Knee"));
        walkPositions=new Vector3[walkingBones.Length];walkRotations=new Quaternion[walkingBones.Length];
        serviceClip=animation.GetClip(d.action);
    }
    // Sample against the simulation clock so pausing, changing speed and resuming are exact.
    public void Pose(string action,float time,float phase=0,bool loop=true){
        if(action!=current){
            for(int i=0;i<joints.Length;i++){joints[i].localPosition=rest[i];joints[i].localRotation=Quaternion.identity;}
            current=action;clip=animation.GetClip(action);started=time;lastSample=-1;
        }
        float t=time-started+phase;
        t=loop?Mathf.Repeat(t,clip.length):Mathf.Clamp(t,0,clip.length);
        if(t==lastSample)return;
        clip.SampleAnimation(gameObject,t);lastSample=t;
    }
    public void Serve(float progress){
        // Keep both feet on their travel cycle while the hands perform the service.
        for(int i=0;i<walkingBones.Length;i++){
            walkPositions[i]=walkingBones[i].localPosition;walkRotations[i]=walkingBones[i].localRotation;
        }
        serviceClip.SampleAnimation(gameObject,progress*serviceClip.length);
        for(int i=0;i<walkingBones.Length;i++){
            walkingBones[i].localPosition=walkPositions[i];walkingBones[i].localRotation=walkRotations[i];
        }
    }
    public void Face(Vector2 heading){
        if(heading.sqrMagnitude>.00001f)
            transform.rotation=Quaternion.LookRotation(new Vector3(heading.x,0,heading.y));
    }
    public void Remove(){gameObject.SetActive(false);Object.Destroy(gameObject);}
}
