using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[Serializable] public class AmbientGroup { public string category; public string[] clips; public int weight; }
[Serializable] public class AmbientCatalog { public AmbientGroup[] items; }

public partial class AegeanGame {
    AudioSource narrator,ambience;
    Dictionary<string,AmbientGroup> settings;
    float nextAmbient;
    int battleTrack;
    static readonly string[] BattleTracks={"Battle1","Battle2","Battle3","Battle4","Battle_long"};
    void SetupAudio(){
        narrator=gameObject.AddComponent<AudioSource>();ambience=gameObject.AddComponent<AudioSource>();
        narrator.playOnAwake=ambience.playOnAwake=false;
        settings=JsonUtility.FromJson<AmbientCatalog>(Resources.Load<TextAsset>("AmbientGroups").text).items
            .Where(a=>a.clips.Length>0).ToDictionary(a=>a.category);
    }
    void Narrate(string name){
        if(automated||muted||string.IsNullOrEmpty(name))return;
        var clip=Resources.Load<AudioClip>("Narration/"+name);
        if(clip==null)return;
        narrator.Stop();narrator.clip=clip;narrator.volume=Mathf.Clamp01(volume*2);narrator.Play();
    }
    void Briefing(){
        if(sim.Adventure!=null){Narrate(sim.Chapter.narration);return;}
        if(sim.data.campaign&&!string.IsNullOrEmpty(sim.Episode?.voice))Narrate(sim.Episode.voice+"_i");
    }
    string SoundGroup(Site site, Land land){
        if(site==null||site.Road){
            switch(land){case Land.Water:return "WATER";case Land.Coast:return "BEACH";case Land.Wood:return "VEGETATION";case Land.Rock:case Land.Cliff:return "ROCKY";default:return "MEADOW";}
        }
        switch(site.key){
            case "well":return "FOUNTAIN";case "house":return "COMMON_HOUSING";case "elite":return "ELITE_HOUSING";
            case "market":return "AGORA_FOOD";case "wheat":case "onion":case "carrot":return "FARMING";
            case "fish":case "urchin":return "SEA";case "store":case "granary":return "STORAGE";
            case "grower":case "grape":case "olive":return "ORCHARD";case "timber":return "TIMBER_MILL";
            case "maintenance":return "MAINTENANCE_OFFICE";case "quarry":return "MARBLE_QUARRY";
            case "healer":return "INFIRMARY";case "trade":return "TRADE";case "college":case "podium":return "PHILOSOPHY";
            case "army":case "armor":return "ARMORY";case "tower":case "wall":case "guard":return "DEFENSIVE";
            case "gym":return "GYMNASIUM";case "drama":return "DRAMA";case "theatre":return "THEATRE";
            case "sheep":case "pasture":return "SHEEP_FARM";case "goat":case "dairy":return "GOAT_FARM";
            case "bronze":return "FOUNDRY";case "wharf":return "TRIREME_WHARF";case "ranch":return "HORSE_RANCH";
            case "mint":return "MINT";case "garden":return "BEAUTIFICATION";case "hunt":return "HUNTING";
            case "palace":return "PALACE";case "stadium":return "STADIUM";
            default:return CitySimulation.IsSanctuary(site.key)?"SANCTUARY":"WORKSHOPS";
        }
    }
    void SoundAt(Vector2Int p,bool inspect){
        if(muted||automated)return;
        if(!settings.TryGetValue(SoundGroup(sim.At(p.x,p.y),sim.land.Get(p.x,p.y)),out var group))return;
        if(!inspect&&UnityEngine.Random.Range(0,100)>=group.weight)return;
        var name=group.clips[UnityEngine.Random.Range(0,group.clips.Length)];
        var clip=Resources.Load<AudioClip>("Ambient/"+name);
        if(clip!=null)ambience.PlayOneShot(clip,inspect?.42f:.20f);
    }
    void MixSound(){
        if(automated)return;
        narrator.mute=ambience.mute=fx.mute=music.mute=muted;
        ambience.volume=fx.volume=narrator.volume=Mathf.Clamp01(volume*2f);
        music.volume=volume*(narrator.isPlaying?.35f:1f);
        if(muted||paused||page!=""||Time.unscaledTime<nextAmbient)return;
        nextAmbient=Time.unscaledTime+3f;
        Vector2 center=view.center+UnityEngine.Random.insideUnitCircle*view.zoom*.62f;
        SoundAt(Vector2Int.RoundToInt(center),false);
    }
}
