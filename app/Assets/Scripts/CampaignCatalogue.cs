using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

[Serializable] public class CampaignRoad { public int x, z, dx, dz, length; }
[Serializable] public class CampaignPlot { public string key; public int x, z, people, level, vendors; }
[Serializable] public class CampaignStock { public string good; public int loads; }
[Serializable] public struct CampaignPoint {
    public int x, y;
    public static implicit operator Vector2(CampaignPoint p) => new Vector2(p.x,p.y);
    public static implicit operator Vector2Int(CampaignPoint p) => new Vector2Int(p.x,p.y);
}
[Serializable] public class CampaignLayout {
    public int cameraX, cameraZ;
    public CampaignRoad[] roads;
    public CampaignPlot[] sites, expansion;
    public CampaignStock[] stock;
    public CampaignPoint landing, inland, target;
}
[Serializable] public class CampaignOffer {
    public string good;
    public bool buy;
    public int[] prices;
    public int Good => Array.IndexOf(CitySimulation.Goods, good);
}
[Serializable] public class CampaignPartner {
    public string id, name, role, transport;
    public int reveal;
    public CampaignOffer[] offers;
}
[Serializable] public class CampaignGoal {
    public string kind, label, unit, partner, good;
    public int target;
}
[Serializable] public class CampaignChapter {
    public string id, title, briefing, completion, loss, entry, narration;
    public string[] buildings;
    public int ordinal;
    public CampaignGoal[] goals;
}
[Serializable] public class CampaignAdventure {
    public string id, civilization, title, settlement, premise, preview, ending, local, ally, hostile;
    public string localFigure, allyFigure, hostileFigure;
    public int map, year, funds, arrivals, warningMonths, raiders, reliefSize, integrity;
    public string[] buildings;
    public CampaignLayout layout;
    public CampaignPartner[] partners;
    public CampaignChapter[] episodes;
    public CitySave NewCity(string difficulty) => new CitySave {
        civilizationId = civilization, adventureId = id, map = map, campaign = true, difficulty = difficulty
    };
}
[Serializable] public class CampaignCivilization { public string id, name; public string[] adventures; }

public sealed class UnavailableCityContent : Exception {
    public UnavailableCityContent(string id) : base("This city needs unavailable content: " + id + ".") { }
}

[Serializable] public class CampaignCatalogue {
    public CampaignCivilization[] civilizations;
    public CampaignAdventure[] adventures;
    [NonSerialized] public MapInfo[] maps;
    [NonSerialized] public Scenario[] greek;
    static CampaignCatalogue current;
    public static CampaignCatalogue Current {
        get {
            if (current == null) {
                var result = JsonUtility.FromJson<CampaignCatalogue>(Resources.Load<TextAsset>("Campaigns/Mycenaean").text);
                result.maps = JsonUtility.FromJson<MapList>(Resources.Load<TextAsset>("Maps/index").text).maps;
                result.greek = JsonUtility.FromJson<ScenarioFile>(Resources.Load<TextAsset>("Scenarios").text).items;
                result.BindGreekEntries();
                result.Validate();
                current = result;

            }
            return current;
        }
    }

    void BindGreekEntries() {
        Require(maps.Length == greek.Length && maps.Select((m,i) => m.id == i && greek[i].map == i).All(m => m),
            "Greek map and scenario catalogue");
        var entries=new List<string>();
        for(int map=-1; map<maps.Length; map++) {
            entries.Add(GreekId(new CitySave {map=map}));
            if(map>=0) entries.Add(GreekId(new CitySave {map=map,campaign=true}));
            entries.Add(GreekId(new CitySave {map=map,military=true}));
            entries.Add(GreekId(new CitySave {map=map,freePlay=true}));
        }
        civilizations.Single(c=>c.id=="greek").adventures=entries.ToArray();
    }

    public static string GreekId(CitySave s) {
        var location = s.map == -1 ? "kallipolis" : "map-" + s.map;
        return location + (s.campaign ? "-adventure" : s.military ? "-military" : s.freePlay ? "-sandbox" : "-city");
    }

    public CampaignAdventure Resolve(CitySave s, bool legacy) {
        if (legacy && string.IsNullOrEmpty(s.civilizationId) && string.IsNullOrEmpty(s.adventureId)) {
            s.civilizationId = "greek";
            s.adventureId = GreekId(s);
        }
        if (s.civilizationId == "greek") {
            if(!legacy && !civilizations.Single(c=>c.id=="greek").adventures.Contains(s.adventureId))
                throw new UnavailableCityContent(s.adventureId);
            Require(s.map>=-1 && s.map<maps.Length && s.adventureId==GreekId(s),"Greek map or mode mismatch");
            return null;
        }
        if (s.civilizationId != "mycenaean") throw new UnavailableCityContent(s.civilizationId);
        var adventure = adventures.FirstOrDefault(a => a.id == s.adventureId);
        if (adventure == null) throw new UnavailableCityContent(s.adventureId);
        Require(s.map == adventure.map && s.campaign && !s.freePlay && !s.military, "Campaign terrain or mode");
        return adventure;
    }

    internal static void Require(bool condition, string message) {
        if (!condition) throw new InvalidDataException(message);
    }
    static void Unique(IEnumerable<string> values, string category) {
        var ids = new HashSet<string>();
        foreach (string id in values) Require(!string.IsNullOrEmpty(id) && ids.Add(id), "Invalid " + category + " ID: " + id);
    }
    static void ValidateTerrain(CampaignAdventure a, Dictionary<string,BuildingRule> rules) {
        var land=new CityLand(a.map);
        var occupied=new HashSet<Vector2Int>();
        var roads=new HashSet<Vector2Int>();
        bool Taken(int x,int z) => occupied.Contains(new Vector2Int(x,z));
        foreach(var road in a.layout.roads) {
            Require(road.length>0 && Math.Abs(road.dx)+Math.Abs(road.dz)==1,"Invalid road in "+a.id);
            for(int i=0;i<road.length;i++){
                var p=new Vector2Int(road.x+i*road.dx,road.z+i*road.dz);
                Require(land.Buildable(p.x,p.y) && occupied.Add(p),"Road overlap or invalid ground in "+a.id);
                roads.Add(p);
            }
        }
        var connected=new HashSet<Vector2Int>();
        var queue=new Queue<Vector2Int>();
        queue.Enqueue(roads.First());
        while(queue.Count>0){
            var p=queue.Dequeue();
            if(!connected.Add(p))continue;
            foreach(var dir in CitySimulation.Dirs)if(roads.Contains(p+dir) && !connected.Contains(p+dir))queue.Enqueue(p+dir);
        }
        Require(roads.Count==connected.Count,"Disconnected roads in "+a.id);
        foreach(var plot in a.layout.sites.Concat(a.layout.expansion)){
            var rule=rules[plot.key];
            Require(a.episodes[0].buildings.Contains(plot.key) &&
                CitySimulation.FitsGround(land,plot.key,plot.x,plot.z,rule.w,rule.h,Taken,out _),"Invalid plot "+plot.key+" in "+a.id);
            bool access=false;
            for(int z=plot.z;z<plot.z+rule.h;z++)for(int x=plot.x;x<plot.x+rule.w;x++){
                var p=new Vector2Int(x,z);
                occupied.Add(p);
                access |= CitySimulation.Dirs.Any(dir=>roads.Contains(p+dir));
            }
            Require(access,"No road to "+plot.key+" in "+a.id);
        }
        if(a.id=="coastal-watch"){
            foreach(var entry in new[]{a.layout.landing,a.layout.inland}){
                Vector2 p=entry;
                while(p!=(Vector2)a.layout.target){
                    Require(land.Buildable(Mathf.RoundToInt(p.x),Mathf.RoundToInt(p.y)),"Impassable harbor approach");
                    p=Vector2.MoveTowards(p,a.layout.target,.5f);
                }
                Require(land.Buildable(a.layout.target.x,a.layout.target.y),"Invalid harbor target");
            }
        }
    }

    public void Validate() {
        Unique(civilizations.Select(c => c.id), "civilization");
        Unique(civilizations.SelectMany(c=>c.adventures), "owned adventure");
        Unique(adventures.Select(a => a.id), "adventure");
        var owner = civilizations.Single(c => c.id == "mycenaean");
        Require(civilizations.Any(c => c.id == "greek") &&
            owner.adventures.OrderBy(i => i).SequenceEqual(adventures.Select(a => a.id).OrderBy(i => i)) &&
            owner.adventures.Contains("broken-route") && owner.adventures.Contains("coastal-watch"), "Civilization ownership");
        var rules = JsonUtility.FromJson<RulesFile>(Resources.Load<TextAsset>("CityRules").text);
        var normal=rules.buildings.Where(r=>r.difficulty=="Normal").ToDictionary(r=>r.key);
        var keys = new HashSet<string>(normal.Keys);
        foreach (var a in adventures) {
            Require(a.civilization == owner.id && a.episodes.Length == 3 && !string.IsNullOrWhiteSpace(a.preview), a.id + " episodes");
            Require(Resources.Load<TextAsset>("Maps/map" + a.map) != null && a.buildings.All(keys.Contains), a.id + " resources");
            ValidateTerrain(a,normal);
            Unique(a.episodes.Select(e => e.id), "episode");
            Unique(a.partners.Select(p => p.id), "partner");
            string exclusive = a.id == "broken-route" ? "Armor" : "Fish";
            foreach (var p in a.partners) {
                Unique(p.offers.Select(o => o.good + "/" + o.buy), "offer");
                Require(p.reveal >= 0 && p.reveal < 3 && (p.transport == "sea" || p.transport == "land"), p.id);
                foreach (var o in p.offers)
                    Require(o.Good >= 0 && o.prices.Length == 3 && o.prices.All(n => n >= 0) && o.prices.Any(n => n > 0)
                        && !(o.buy && o.good == exclusive), "Invalid offer at " + p.id);
            }
            Require(!a.layout.stock.Any(s => s.good == exclusive || Array.IndexOf(CitySimulation.Goods,s.good) < 0 || s.loads <= 0)
                && (a.id != "broken-route" || !a.buildings.Contains("bronze")), a.id + " sources");
            for (int i = 0; i < a.episodes.Length; i++) {
                var e = a.episodes[i];
                Require(e.ordinal == i+1 && !string.IsNullOrWhiteSpace(e.briefing) && e.goals.Length > 0, e.id);
                Require(e.buildings != null && e.buildings.Length>0 && e.buildings.All(k=>a.buildings.Contains(k)) &&
                    (string.IsNullOrEmpty(e.narration) || Resources.Load<AudioClip>("Narration/"+e.narration)!=null), e.id+" resources");
                foreach (var g in e.goals) Require(CitySimulation.CampaignGoalKinds.Contains(g.kind) && g.target > 0 &&
                    !string.IsNullOrEmpty(g.unit) && (string.IsNullOrEmpty(g.partner) || a.partners.Any(p => p.id == g.partner))
                    && (string.IsNullOrEmpty(g.good) || Array.IndexOf(CitySimulation.Goods,g.good) >= 0), e.id + " goal " + g.kind);
            }
            foreach (string id in new[] {a.localFigure, a.allyFigure, a.hostileFigure}) {
                var figure = CityCharacters.Get(id);
                Require(figure.clips.Contains("Walk") && figure.clips.Contains(figure.action) && figure.Prefab != null, id);
            }
        }
    }
}
