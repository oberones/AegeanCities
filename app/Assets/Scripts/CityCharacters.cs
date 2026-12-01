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
    public readonly Bounds modelBounds;
    public readonly Site site;
    readonly CitySimulation.Walker walker;
    public readonly Company company;
    public readonly int formationSlot;
    public bool Present => gameObject != null && gameObject.activeInHierarchy;
    public string Action { get; private set; }
    public bool Walking => current == "Walk" || current == "Pull cart";
    public string Activity {
        get {
            if(walker!=null)return walker.Activity;
            if(formationSlot>=0){
                if(company==null){
                    if(Walking)return "Advancing on the city";
                    return Action=="Idle"?"Holding position":"Attacking the city";
                }
                if(company.engaged)return "Fighting the invaders";
                if(company.marching)return company.home?"Returning to the palace":"Marching with the company";
                return "Holding position";
            }
            return Action;
        }
    }
    static readonly string[] compass = {"North","Northeast","East","Southeast","South","Southwest","West","Northwest"};
    public string Facing => compass[Mathf.RoundToInt(transform.eulerAngles.y / 45f) % 8];
    readonly Animation animation;
    readonly Transform[] joints;
    readonly Vector3[] rest;
    readonly Transform[] walkingBones;
    readonly Vector3[] walkPositions;
    readonly Quaternion[] walkRotations;
    readonly AnimationClip serviceClip;
    string current;
    AnimationClip clip;
    readonly Transform[] cartWheels;
    float started,lastSample=-1;
    public CharacterFigure(CharacterDesign d,Transform parent,float scale,Site site=null,Company company=null,int formationSlot=-1,CitySimulation.Walker walker=null){
        design=d;gameObject=Object.Instantiate(d.Prefab,parent,false);
        this.site=site;this.company=company;this.formationSlot=formationSlot;this.walker=walker;
        gameObject.name=d.name;transform.localScale=Vector3.one*scale;
        animation=gameObject.GetComponent<Animation>();
        var skin=gameObject.GetComponent<SkinnedMeshRenderer>();
        modelBounds=skin.sharedMesh.bounds;
        joints=skin.bones;
        rest=Array.ConvertAll(joints,b=>b.localPosition);
        walkingBones=Array.FindAll(joints,b=>b.name=="Spine"||b.name=="Root"||b.name.StartsWith("Thigh")||b.name.StartsWith("Knee"));
        walkPositions=new Vector3[walkingBones.Length];walkRotations=new Quaternion[walkingBones.Length];
        serviceClip=animation.GetClip(d.action);
        if (d.id == "moving-household") cartWheels = Array.FindAll(joints,b => b.name == "WheelL" || b.name == "WheelR");
    }
    // Sample against the simulation clock so pausing, changing speed and resuming are exact.
    public void Pose(string action,float time,float phase=0,bool loop=true){
        Action=action;
        if(action!=current){
            for(int i=0;i<joints.Length;i++){joints[i].localPosition=rest[i];joints[i].localRotation=Quaternion.identity;}
            current=action;clip=animation.GetClip(action);started=time;lastSample=-1;
        }
        float t=time-started+phase;
        t=loop?Mathf.Repeat(t,clip.length):Mathf.Clamp(t,0,clip.length);
        if(t==lastSample)return;
        clip.SampleAnimation(gameObject,t);lastSample=t;
    }
    public void PoseJourney(HouseholdJourney trip) {
        const float wheelRadius = .34f;
        float revolutions = trip.distance / (2 * Mathf.PI * wheelRadius * transform.localScale.x);
        string action = trip.AtDestination ? design.action : "Pull cart";
        float progress = trip.AtDestination ? trip.unloading / CitySimulation.UnloadSeconds : Mathf.Repeat(revolutions,1);
        var motion = action == current ? clip : animation.GetClip(action);
        Pose(action,0,progress * motion.length,false);
        foreach (var wheel in cartWheels) wheel.localRotation = Quaternion.AngleAxis(360 * revolutions,Vector3.right);
    }
    public void Serve(float progress){
        Action=design.action;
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
    public void CopyPoseFrom(CharacterFigure other){
        for(int i=0;i<joints.Length;i++){
            joints[i].localPosition=other.joints[i].localPosition;
            joints[i].localRotation=other.joints[i].localRotation;
        }
        // Resume gallery sampling from scratch if this portrait is reused there.
        current=null;
    }
    public void Remove(){gameObject.SetActive(false);Object.Destroy(gameObject);}
}
