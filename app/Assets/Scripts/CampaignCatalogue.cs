using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

[Serializable] public class CampaignRoad { public int x, z, dx, dz, length; }
[Serializable] public class CampaignPlot { public string id, key; public int x, z, people, level, vendors; public bool rotated; }
[Serializable] public class CampaignStock { public string good; public int loads; }
[Serializable] public struct CampaignPoint {
    public int x, y;
    public static implicit operator Vector2(CampaignPoint p) => new Vector2(p.x,p.y);
    public static implicit operator Vector2Int(CampaignPoint p) => new Vector2Int(p.x,p.y);
}
[Serializable] public class CampaignPlace {
    public string id, name, plot;
    public CampaignPoint gate;
    public bool landmark, staging, water;
}
[Serializable] public class CampaignCorridor {
    public string id, mode, variant;
    public int capacity;
    public CampaignPoint[] cells;
}
[Serializable] public class EpisodeDifficulty {
    public string id;
    public int travelTicks, crewRation, watchCrew, warningTicks, foodReserve, winterInterval, shipmentCost, escapeDeadline, upperCarriers;
}
[Serializable] public class CivilizationSequence {
    public EpisodeDifficulty[] balance;
    public string id, name, premise, startId;
    public string[] campaigns, difficulties;
}
[Serializable] public class SequenceCampaign {
    public string id, sequenceId, title, premise, challenge, preceding;
    public int order;
    public string[] episodes;
}
[Serializable] public class EpisodeObjective {
    public string id, good, unit, condition, warning, remedy, finish, loss, label;
    public string[] recipients, sources;
    public int quantity, startTick, endTick, payment;
}
[Serializable] public class EpisodeEvent {
    public string id, actor, place, trigger, sign, response, cost, effect, recovery, corridor;
    public int tick;
}
[Serializable] public class EpisodeNote {
    public string setting, limit, inventions;
    public string[] citations;
}
[Serializable] public class SequenceEpisode {
    public string id, campaignId, title, landscapeId, layoutId, period, briefing, closing;
    public int order, landscapeRevision;
    public string[] buildings, cast;
    public EpisodeObjective[] objectives;
    public EpisodeEvent[] events;
    public EpisodeNote note;
    [NonSerialized] public CampaignLayout layout;

    internal SequenceEpisode WithSavedLayout(CampaignLayout savedLayout) {
        var saved=(SequenceEpisode)MemberwiseClone();
        saved.layout=savedLayout;
        saved.layoutId=savedLayout.id;
        return saved;
    }
}
[Serializable] public class CampaignLayout {
    public string id, landscapeId;
    public int landscapeRevision, year, funds, month, cameraX, cameraZ;
    public CampaignPlace[] places;
    public CampaignCorridor[] corridors;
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
    [NonSerialized] public SequenceEpisode episode;
    public StartDefinition ForEpisode(SequenceEpisode selected) {
        var start = (StartDefinition)MemberwiseClone();
        start.episode = selected;
        start.layout = selected.layout;
        start.layoutId = selected.layoutId;
        start.landscapeId = selected.landscapeId;
        start.landscapeRevision = selected.landscapeRevision;
        return start;
    }
    public CitySave NewCity(string difficulty) {
        CampaignCatalogue.Require(difficulties.Contains(difficulty), "Unsupported difficulty " + difficulty);
        return new CitySave {
            edition = CitySave.Edition, version = CitySave.Schema, startId = id, landscapeId = landscapeId,
            landscapeRevision = landscapeRevision, difficulty = difficulty, civilizationId = episode != null ? "mycenaean" : "aegean",
            adventureId = adventureId, lessonId = lessonId, layoutId = layoutId,
            run = episode == null ? null : new SequenceRun { sequenceId = id, episodeId = episode.id,
                campaignId = episode.campaignId, difficulty = difficulty, lifecycle = "active" }
        };
    }
}
[Serializable] class StartFile { public string stage; public StartDefinition[] starts; }
public sealed class UnavailableCityContent : Exception {
    public UnavailableCityContent(string id) : base("This city needs unavailable content: " + id + ".") { }
}

[Serializable] public class CampaignCatalogue {
    public CivilizationSequence sequence;
    public SequenceCampaign[] campaigns;
    public SequenceEpisode[] episodes;
    public SequenceCampaign Campaign(string id) => campaigns.FirstOrDefault(c => c.id == id) ?? throw new UnavailableCityContent(id);
    public SequenceEpisode Episode(string id) => episodes.FirstOrDefault(e => e.id == id) ?? throw new UnavailableCityContent(id);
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
            catalogue.ValidateSequence();
            var sequence = catalogue.sequence;
            var modes = new Dictionary<string,string> { {sequence.startId,"campaign"}, {"tutorial","tutorial"},
                {"kallipolis","town"}, {"open-play","open"} };
            Require(modes.Keys.ToHashSet().SetEquals(catalogue.starts.Select(s => s.id)), "Public start catalogue");
            foreach (var start in catalogue.starts) {
                Require(start.ruleset == RulesFile.Identifier && !string.IsNullOrWhiteSpace(start.title) &&
                    !string.IsNullOrWhiteSpace(start.preview) && start.difficulties?.Length > 0 &&
                    start.difficulties.Contains("Normal") && start.difficulties.All(d => RulesFile.Difficulties.Contains(d)), start.id + " rules");
                Unique(start.difficulties, start.id + " difficulty");
                Require(start.mode == modes[start.id], start.id + " mode");
                Require((start.mode == "tutorial") == !string.IsNullOrEmpty(start.lessonId) &&
                    string.IsNullOrEmpty(start.adventureId),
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
                    var first = catalogue.Episode(catalogue.Campaign(sequence.campaigns[0]).episodes[0]);
                    Require(start.id == sequence.startId && start.layoutId == first.layoutId &&
                        start.difficulties.SequenceEqual(sequence.difficulties), "Campaign entry");
                    start.episode = first;
                }
            }

            catalogue.Validate();
            current = catalogue;
            return current;
        }
    }
    public StartDefinition Start(string id) => starts.FirstOrDefault(s => s.id == id) ?? throw new UnavailableCityContent(id);
    public StartDefinition Resolve(CitySave city) {
        var start = Start(city.startId);
        if (sequence != null && !string.IsNullOrEmpty(sequence.id) && start.id == sequence.startId) {
            ValidateRun(city);
            var episode=Episode(city.run.episodeId);
            // An existing town keeps its gate, road endpoint and carts already on that road.
            if (episode.id=="five-cups" && city.layoutId=="FeastVillage")
                episode=episode.WithSavedLayout(Read<CampaignLayout>("Layouts/FeastVillage"));
            start = start.ForEpisode(episode);
        }
        if (city.edition != CitySave.Edition || city.version != CitySave.Schema ||
            city.layoutId != start.layoutId || city.landscapeId != start.landscapeId || city.landscapeRevision != start.landscapeRevision)
            throw new UnavailableCityContent(city.startId + " / " + city.landscapeId + " rev " + city.landscapeRevision);
        Require(start.difficulties.Contains(city.difficulty) &&
            (city.adventureId ?? "") == (start.adventureId ?? "") && (city.lessonId ?? "") == (start.lessonId ?? "") &&
            city.civilizationId == (start.episode != null ? "mycenaean" : "aegean"), start.id + " save mode");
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

    }

    public string[] EpisodeOrderIds() => sequence.campaigns.SelectMany(id => Campaign(id).episodes).ToArray();

    public void ValidateRun(CitySave city) {
        var run = city.run;
        var ids = EpisodeOrderIds();
        int index = Array.IndexOf(ids,run.episodeId);
        bool finished = run.lifecycle == "result" || run.lifecycle == "ending";
        Require(index >= 0 && run.sequenceId == sequence.id && run.campaignId == Episode(ids[index]).campaignId &&
            run.difficulty == city.difficulty && sequence.difficulties.Contains(run.difficulty) &&
            run.outcomes.Count == index + (finished ? 1 : 0) &&
            run.outcomes.Select(o => o.episodeId).SequenceEqual(ids.Take(run.outcomes.Count)),"Completed episode history");
        string next = finished && index+1 < ids.Length ? ids[index+1] : "";
        Require((run.nextEpisode ?? "") == next && (run.lifecycle == "ending") == (finished && index == ids.Length-1) &&
            (run.lifecycle == "ending") == !string.IsNullOrEmpty(run.finalAccount),"Episode successor and ending");
        Require(run.entry.sources.SequenceEqual(ids.Take(index)), "Entry history");
        var incoming = index == 0 ? new EpisodeInheritance() : run.outcomes[index-1].choices;
        Require((run.entry.hera ?? "") == (incoming.hera ?? "") && (run.entry.relief ?? "") == (incoming.relief ?? "") &&
            (run.entry.cart ?? "") == (incoming.cart ?? "") && (run.entry.departure ?? "") == (incoming.departure ?? ""),
            "Entry choices");
        for (int i = 0; i < run.outcomes.Count; i++) {
            var choice = run.outcomes[i].choices;
            Require(choice != null && !string.IsNullOrEmpty(run.outcomes[i].narrative) &&
                new[]{"honored","broken","declined"}.Contains(choice.hera) &&
                (i < 1 ? string.IsNullOrEmpty(choice.relief) && string.IsNullOrEmpty(choice.departure) :
                    new[]{"grain","tools"}.Contains(choice.relief) && new[]{"quay","beach"}.Contains(choice.departure)) &&
                (i < 3 ? string.IsNullOrEmpty(choice.cart) : new[]{"seed","millstones"}.Contains(choice.cart)),
                "Outcome choices " + ids[i]);
            if (i > 0) {
                var prior = run.outcomes[i-1].choices;
                Require(prior.hera == choice.hera && (i == 1 || prior.relief == choice.relief && prior.departure == choice.departure) &&
                    (i <= 3 || prior.cart == choice.cart),"Changed inheritance " + ids[i]);
            }
        }
    }

    public CitySimulation OpenEpisode(string episodeId,string difficulty,SequenceRun previous = null) {
        var episode = Episode(episodeId);
        var start = Start(sequence.startId).ForEpisode(episode);
        var state = start.NewCity(difficulty);
        var run = state.run;
        run.sequenceId = sequence.id;
        if (previous != null) {
            Require(previous.difficulty == difficulty && (previous.lifecycle == "result" && previous.nextEpisode == episodeId ||
                previous.lifecycle == "failed" && previous.episodeId == episodeId),"Episode transition");
            run.outcomes.AddRange(previous.outcomes);
            if (previous.lifecycle == "failed") run.entry = previous.entry;
            else run.entry = JsonUtility.FromJson<EpisodeInheritance>(JsonUtility.ToJson(previous.outcomes.Last().choices));
            run.entry.sources = run.outcomes.Select(o => o.episodeId).ToList();
            run.active.choices = JsonUtility.FromJson<EpisodeInheritance>(JsonUtility.ToJson(run.entry));
        }
        ValidateRun(state);
        return new CitySimulation(state,true,start);
    }

    public void ValidateSequence() {
        Require(sequence != null && !string.IsNullOrEmpty(sequence.id) && sequence.difficulties != null &&
            sequence.difficulties.SequenceEqual(RulesFile.Difficulties), "Sequence identity and difficulty choices");
        Require(sequence.balance!=null && sequence.balance.Select(b=>b.id).SequenceEqual(sequence.difficulties) &&
            sequence.balance.All(b=>b.travelTicks>0 && b.crewRation>0 && b.watchCrew>0 && b.warningTicks>0 &&
                b.foodReserve>=2*b.crewRation && b.winterInterval>0 && b.shipmentCost>0 && b.escapeDeadline>0 &&
                b.upperCarriers>0),"Campaign difficulty settings");
        Unique(campaigns.Select(c => c.id),"campaign");
        Unique(episodes.Select(e => e.id),"episode");
        Require(sequence.campaigns.Length == 3 && campaigns.Length == 3 && episodes.Length == 6,"Campaign and episode count");
        Unique(sequence.campaigns,"ordered campaign");
        var ordered = sequence.campaigns.Select(Campaign).ToArray();
        Unique(ordered.SelectMany(c => c.episodes),"ordered episode");
        for (int i = 0; i < ordered.Length; i++) {
            var campaign = ordered[i];
            Require(campaign.sequenceId == sequence.id && campaign.order == i+1 && campaign.episodes.Length == 2 &&
                (campaign.preceding ?? "") == (i == 0 ? "" : ordered[i-1].id),campaign.id + " progression");
            for (int j = 0; j < campaign.episodes.Length; j++) {
                var episode = Episode(campaign.episodes[j]);
                Require(episode.order == j+1 && episode.campaignId == campaign.id,episode.id + " progression");
                episode.layout = Read<CampaignLayout>("Layouts/" + episode.layoutId);
                ValidateOpening(episode);
            }
        }
    }

    public static void ValidateOpening(SequenceEpisode episode) {
        var layout = episode.layout;
        var rules = RulesFile.Current.buildings.ToDictionary(r => r.key);
        Require(layout != null && layout.id == episode.layoutId && layout.landscapeId == episode.landscapeId &&
            layout.landscapeRevision == episode.landscapeRevision && episode.buildings.All(rules.ContainsKey) &&
            layout.sites.Concat(layout.expansion).All(p => episode.buildings.Contains(p.key)),episode.id + " opening");
        ValidateTerrain(new StartDefinition { id=episode.id, layout=layout, landscapeId=episode.landscapeId,
            landscapeRevision=episode.landscapeRevision },rules);
        var land = new CityLand(episode.landscapeId,episode.landscapeRevision);
        var roads = new HashSet<Vector2Int>(layout.roads.SelectMany(r => Enumerable.Range(0,r.length)
            .Select(i => new Vector2Int(r.x+r.dx*i,r.z+r.dz*i))));
        Unique(layout.sites.Select(p => p.id),"opening plot");
        Unique(layout.places.Select(p => p.id),"place");
        foreach (var place in layout.places) {
            Vector2Int gate = place.gate;
            Require(!string.IsNullOrEmpty(place.name) && (place.water ? land.Get(gate.x,gate.y)==Land.Water : roads.Contains(gate)),place.id + " gate");
            if (string.IsNullOrEmpty(place.plot)) continue;
            var plot = layout.sites.Concat(layout.expansion).Single(p => p.id == place.plot);
            var rule = rules[plot.key];
            int w = plot.rotated ? rule.h : rule.w, h = plot.rotated ? rule.w : rule.h;
            Require(CitySimulation.Dirs.Any(d => gate.x+d.x >= plot.x && gate.x+d.x < plot.x+w &&
                gate.y+d.y >= plot.z && gate.y+d.y < plot.z+h),place.id + " plot entrance");
        }
        Unique(layout.corridors.Select(c => c.id),"corridor");
        foreach (var c in layout.corridors) {
            Require((c.mode == "road" || c.mode == "water") && c.capacity >= 0 && c.cells.Length > 0,c.id);
            for (int i = 0; i < c.cells.Length; i++) {
                Vector2Int cell = c.cells[i];
                Require(c.mode == "road" ? roads.Contains(cell) : land.Get(cell.x,cell.y) == Land.Water,c.id + " terrain");
                if (i > 0) Require((cell-(Vector2Int)c.cells[i-1]).sqrMagnitude == 1,c.id + " discontinuity");
            }
        }
        var variants = layout.corridors.Where(c => !string.IsNullOrEmpty(c.variant)).ToArray();
        foreach (var selected in variants) {
            var open = new HashSet<Vector2Int>(roads);
            foreach (var other in variants.Where(c => c.variant != selected.variant))
                open.ExceptWith(other.cells.Select(p => (Vector2Int)p));
            var reachable = new HashSet<Vector2Int>();
            var queue = new Queue<Vector2Int>();
            queue.Enqueue(selected.cells[0]);
            while (queue.Count > 0) {
                var cell = queue.Dequeue();
                if (!open.Contains(cell) || !reachable.Add(cell)) continue;
                foreach (var d in CitySimulation.Dirs) queue.Enqueue(cell+d);
            }
            Require(layout.places.Where(p => !string.IsNullOrEmpty(p.plot)).All(p => reachable.Contains(p.gate)),
                episode.id + " disconnected inherited approach " + selected.variant);
        }
        var places = new HashSet<string>(layout.places.Select(p => p.id));
        Unique(episode.objectives.Select(g => g.id),"objective");
        Unique(episode.events.Select(e => e.id),"event");
        foreach (var g in episode.objectives) {
            Require(g.quantity > 0 && g.recipients.Length > 0 && g.recipients.All(places.Contains) &&
                g.sources.All(places.Contains) && !string.IsNullOrWhiteSpace(g.unit) &&
                !string.IsNullOrWhiteSpace(g.condition) && !string.IsNullOrWhiteSpace(g.remedy) &&
                g.startTick >= 0 && (g.endTick == 0 || g.endTick > g.startTick && !string.IsNullOrWhiteSpace(g.warning)),
                g.id + " objective");
            Unique(g.recipients,g.id + " recipient");
        }
        foreach (var e in episode.events) Require(places.Contains(e.place) && !string.IsNullOrEmpty(e.actor) &&
            !string.IsNullOrEmpty(e.trigger) && e.tick >= 0 && (string.IsNullOrEmpty(e.corridor) ||
            layout.corridors.Any(c => c.id == e.corridor)),e.id + " event");
    }

    public void Validate() {
        var rules = RulesFile.Current;
        rules.Validate();
        var normal=rules.buildings.ToDictionary(r=>r.key);
        foreach (var start in starts.Where(s => s.mode != "campaign")) ValidateTerrain(start,normal);
        ValidateSequence();
    }
}
