using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

[Serializable] public class CampaignRoad { public int x, z, dx, dz, length; }
[Serializable] public class CampaignPlot { public string key; public int x, z, people, level, vendors; public bool rotated; }
[Serializable] public class CampaignStock { public string good; public int loads; }
[Serializable] public struct CampaignPoint {
    public int x, y;
    public static implicit operator Vector2(CampaignPoint p) => new Vector2(p.x,p.y);
    public static implicit operator Vector2Int(CampaignPoint p) => new Vector2Int(p.x,p.y);
}
[Serializable] public class CampaignLayout {
    public string id, landscapeId;
    public int landscapeRevision, year, funds, month, cameraX, cameraZ;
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
    public string id, title, briefing, completion, loss, entry;
    public string[] buildings;
    public int ordinal;
    public CampaignGoal[] goals;
}
[Serializable] public class CampaignAdventure {
    public string id, civilization, title, settlement, premise, preview, ending, local, ally, hostile;
    public string localFigure, allyFigure, hostileFigure;
    public string landscapeId;
    public int landscapeRevision;
    public int map, year, funds, arrivals, warningMonths, raiders, reliefSize, integrity;
    public string[] buildings;
    public CampaignLayout layout;
    public CampaignPartner[] partners;
    public CampaignChapter[] episodes;
    public CitySave NewCity(string difficulty) => CampaignCatalogue.Current.Start(id).NewCity(difficulty);
}
[Serializable] public class StartDefinition {
    public string id, title, preview, mode, landscapeId, layoutId, ruleset, adventureId, lessonId;
    public int landscapeRevision;
    public string[] difficulties;
    [NonSerialized] public CampaignLayout layout;
    [NonSerialized] public CampaignAdventure adventure;
    [NonSerialized] public TutorialLesson lesson;
    public CitySave NewCity(string difficulty) {
        CampaignCatalogue.Require(difficulties.Contains(difficulty), "Unsupported difficulty " + difficulty);
        return new CitySave {
            edition = CitySave.Edition, version = CitySave.Schema, startId = id, landscapeId = landscapeId,
            landscapeRevision = landscapeRevision, difficulty = difficulty, civilizationId = adventure?.civilization ?? "aegean",
            adventureId = adventureId, lessonId = lessonId
        };
    }
}
[Serializable] class StartFile { public string stage; public StartDefinition[] starts; }
public sealed class UnavailableCityContent : Exception {
    public UnavailableCityContent(string id) : base("This city needs unavailable content: " + id + ".") { }
}

[Serializable] public class CampaignCatalogue {
    public CampaignAdventure[] adventures;
    [NonSerialized] public StartDefinition[] starts;
    public string Stage { get; private set; }
    static CampaignCatalogue current;

    internal static T Read<T>(string name) {
        var asset = Resources.Load<TextAsset>(name);
        if (asset == null) throw new UnavailableCityContent(name);
        return JsonUtility.FromJson<T>(asset.text);
    }

    public static CampaignCatalogue Current {
        get {
            if (current != null) return current;
            var catalogue = Read<CampaignCatalogue>("Campaigns/Mycenaean");
            var entries = Read<StartFile>("Starts");
            catalogue.starts = entries.starts;
            Require(entries.stage == "milestone" || entries.stage == "ga", "Unknown release stage");
            catalogue.Stage = entries.stage;
            Unique(catalogue.starts.Select(s => s.id), "start");
            Unique(catalogue.adventures.Select(a => a.id), "adventure");
            var ids = new HashSet<string>(catalogue.starts.Select(s => s.id));
            var modes = new Dictionary<string,string> {
                {"broken-route","campaign"}, {"coastal-watch","campaign"}, {"tutorial","tutorial"},
                {"kallipolis","town"}, {"open-play","open"}
            };
            Require(ids.Contains("broken-route") && ids.IsSubsetOf(modes.Keys) &&
                (entries.stage != "ga" || ids.SetEquals(modes.Keys)), "Unsupported release catalogue");
            foreach (var start in catalogue.starts) {
                Require(start.ruleset == RulesFile.Identifier && !string.IsNullOrWhiteSpace(start.title) &&
                    !string.IsNullOrWhiteSpace(start.preview) && start.difficulties?.Length > 0 &&
                    start.difficulties.Contains("Normal") && start.difficulties.All(d => RulesFile.Difficulties.Contains(d)), start.id + " rules");
                Unique(start.difficulties, start.id + " difficulty");
                Require(start.mode == modes[start.id], start.id + " mode");
                Require((start.mode == "tutorial") == !string.IsNullOrEmpty(start.lessonId) &&
                    (start.mode == "campaign" ? start.adventureId == start.id : string.IsNullOrEmpty(start.adventureId)),
                    start.id + " content");
                if (start.mode == "tutorial") {
                    var lesson = start.lesson = Read<TutorialLesson>("Tutorials");
                    Require(lesson.id == start.lessonId && !string.IsNullOrWhiteSpace(lesson.title) &&
                        lesson.objectives?.Length == 4 && lesson.objectives.All(t => !string.IsNullOrWhiteSpace(t)) &&
                        lesson.instructions?.Length == 4 && lesson.instructions.All(t => !string.IsNullOrWhiteSpace(t)),
                        start.id + " lesson steps");
                }
                start.layout = Read<CampaignLayout>("Layouts/" + start.layoutId);
                Require(start.layout.id == start.layoutId && start.layout.landscapeId == start.landscapeId &&
                    start.layout.landscapeRevision == start.landscapeRevision, start.id + " layout identity");
                if (start.mode == "campaign") {
                    start.adventure = catalogue.adventures.Single(a => a.id == start.adventureId);
                    start.adventure.layout = start.layout;
                    start.adventure.year = start.layout.year;
                    start.adventure.funds = start.layout.funds;
                    start.adventure.landscapeId = start.landscapeId;
                    start.adventure.landscapeRevision = start.landscapeRevision;
                }
            }
            Require(catalogue.adventures.All(a => catalogue.starts.Count(s => s.adventure == a) == 1), "Unbound campaign data");
            catalogue.Validate();
            current = catalogue;
            return current;
        }
    }
    public StartDefinition Start(string id) => starts.FirstOrDefault(s => s.id == id) ?? throw new UnavailableCityContent(id);
    public StartDefinition Resolve(CitySave city) {
        var start = Start(city.startId);
        if (city.edition != CitySave.Edition || city.version != CitySave.Schema ||
            city.landscapeId != start.landscapeId || city.landscapeRevision != start.landscapeRevision)
            throw new UnavailableCityContent(city.startId + " / " + city.landscapeId + " rev " + city.landscapeRevision);
        Require(start.difficulties.Contains(city.difficulty) &&
            (city.adventureId ?? "") == (start.adventureId ?? "") && (city.lessonId ?? "") == (start.lessonId ?? "") &&
            city.civilizationId == (start.adventure?.civilization ?? "aegean"), start.id + " save mode");
        return start;
    }
    internal static void Require(bool condition, string message) {
        if (!condition) throw new InvalidDataException(message);
    }
    static void Unique(IEnumerable<string> values, string category) {
        var ids = new HashSet<string>();
        foreach (string id in values) Require(!string.IsNullOrEmpty(id) && ids.Add(id), "Invalid " + category + " ID: " + id);
    }
    static void ValidateTerrain(StartDefinition start, Dictionary<string,BuildingRule> rules) {
        var a = start.adventure;
        var layout = start.layout;
        var land = new CityLand(start.landscapeId,start.landscapeRevision);
        Require(layout.roads != null && layout.sites != null && layout.expansion != null && layout.stock != null &&
            layout.year > 0 && layout.month >= 0 && layout.month < 12 && layout.funds >= 0 && land.Contains(layout.cameraX,layout.cameraZ),
            start.id + " layout");
        var occupied=new HashSet<Vector2Int>();
        var roads=new HashSet<Vector2Int>();
        bool Taken(int x,int z) => occupied.Contains(new Vector2Int(x,z));
        foreach(var road in layout.roads) {
            Require(road.length>0 && Math.Abs(road.dx)+Math.Abs(road.dz)==1,"Invalid road in "+start.id);
            for(int i=0;i<road.length;i++){
                var p=new Vector2Int(road.x+i*road.dx,road.z+i*road.dz);
                Require(land.Buildable(p.x,p.y) && occupied.Add(p),"Road overlap or invalid ground in "+start.id);
                roads.Add(p);
            }
        }
        var connected=new HashSet<Vector2Int>();
        var queue=new Queue<Vector2Int>();
        if (roads.Count > 0) queue.Enqueue(roads.First());
        while(queue.Count>0){
            var p=queue.Dequeue();
            if(!connected.Add(p))continue;
            foreach(var dir in CitySimulation.Dirs)if(roads.Contains(p+dir) && !connected.Contains(p+dir))queue.Enqueue(p+dir);
        }
        Require(roads.Count==connected.Count,"Disconnected roads in "+start.id);
        foreach(var plot in layout.sites.Concat(layout.expansion)){
            var rule=rules[plot.key];
            int w = plot.rotated ? rule.h : rule.w, h = plot.rotated ? rule.w : rule.h;
            Require((a == null || a.episodes[0].buildings.Contains(plot.key)) &&
                CitySimulation.FitsGround(land,plot.key,plot.x,plot.z,w,h,Taken,out _),"Invalid plot "+plot.key+" in "+start.id);
            bool access=false;
            for(int z=plot.z;z<plot.z+h;z++)for(int x=plot.x;x<plot.x+w;x++){
                var p=new Vector2Int(x,z);
                occupied.Add(p);
                access |= CitySimulation.Dirs.Any(dir=>roads.Contains(p+dir));
            }
            Require(access || (start.mode == "tutorial" && plot.key == "house") || (start.mode == "open" && roads.Count == 0),"No road to "+plot.key+" in "+start.id);
        }
        Require(layout.expansion.Any(p => p.key == "house"), start.id + " room to grow");
        Require(layout.stock.All(b => b.loads > 0 && Array.IndexOf(CitySimulation.Goods,b.good) >= 0), start.id + " starting stock");
        Unique(layout.stock.Select(b => b.good),start.id + " stock");
        if (start.lesson!=null) {
            var gap=(Vector2Int)layout.target;
            Require(new[]{"house","granary","market"}.All(k=>layout.sites.Count(p=>p.key==k)==1) &&
                layout.sites.Single(p=>p.key=="house").people==0 && land.Buildable(gap.x,gap.y) && !occupied.Contains(gap) &&
                CitySimulation.Dirs.Any(d=>roads.Contains(gap+d)), "Tutorial town and road repair");
        }
        if(start.id=="coastal-watch"){
            foreach(var entry in new[]{layout.landing,layout.inland}){
                Vector2 p=entry;
                while(p!=(Vector2)layout.target){
                    Require(land.Buildable(Mathf.RoundToInt(p.x),Mathf.RoundToInt(p.y)),"Impassable harbor approach");
                    p=Vector2.MoveTowards(p,layout.target,.5f);
                }
                Require(land.Buildable(layout.target.x,layout.target.y),"Invalid harbor target");
            }
        }
    }

    public void Validate() {
        var rules = RulesFile.Current;
        rules.Validate();
        var normal=rules.buildings.ToDictionary(r=>r.key);
        var keys = new HashSet<string>(normal.Keys);
        foreach (var start in starts) ValidateTerrain(start, normal);
        foreach (var a in adventures) {
            Require(a.civilization == "mycenaean" && a.episodes.Length == 3 && !string.IsNullOrWhiteSpace(a.preview), a.id + " episodes");
            Require(a.buildings.All(keys.Contains), a.id + " resources");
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
                Require(e.buildings != null && e.buildings.Length>0 && e.buildings.All(k=>a.buildings.Contains(k)), e.id+" resources");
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
