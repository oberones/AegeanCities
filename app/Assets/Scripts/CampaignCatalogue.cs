using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

[Serializable] public class CampaignRoad { public string key; public int x, z, dx, dz, length; }
[Serializable] public class CampaignPlot {
    public string id, key;
    public int x, z, people, level, vendors;
    public bool rotated, supplied, philosophy, athletics, theater;
}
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
[Serializable] public class CivilizationSequence {
    public int[] fares, travelTicks, landingTicks;
    public string id, name, premise, startId;
    public string[] campaigns, difficulties;
}
[Serializable] public class SequenceCampaign {
    public string id, sequenceId, title, premise, challenge, preceding, ruler;
    public int order;
    public string[] episodes;
}
[Serializable] public class EpisodeObjective {
    public string id, label, condition, target, good, remedy, result;
    public int quantity;
    public string decision, alternative, alternateLabel, alternateGood, alternateRemedy;
}
[Serializable] public class SequenceEpisode {
    public string id, campaignId, title, landscapeId, period, briefing, closing;
    public int order, landscapeRevision;
    public bool landing, returning;
    public string layoutId => landscapeId;
    public EpisodeObjective[] objectives;
    [NonSerialized] public CampaignLayout layout;
}
[Serializable] public class CampaignLayout {
    public string id, landscapeId;
    public int landscapeRevision, year, funds, month, cameraX, cameraZ;
    public CampaignPlace[] places;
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
            landscapeRevision = landscapeRevision, difficulty = difficulty, civilizationId = mode=="saga" || mode=="refuge" ? "atlantean" : episode != null ? "mycenaean" : "aegean",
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
            Require(new HashSet<string>(modes.Keys).SetEquals(catalogue.starts.Select(s => s.id)), "Public start catalogue");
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
    public StartDefinition Start(string id) {
        if(id!=null && id.StartsWith("isle-",StringComparison.Ordinal)) {
            int index=Array.IndexOf(AtlantisBook.Current.maps,id.Substring(5));
            if(index>=0)return AtlantisBook.Current.Start(index);
        }
        return starts.FirstOrDefault(s => s.id == id) ?? throw new UnavailableCityContent(id);
    }
    public StartDefinition Resolve(CitySave city) {
        var start = Start(city.startId);
        if(city.prayerMonths?.Length==12)Array.Resize(ref city.prayerMonths,14);
        if(city.devotion==null || city.devotion.Length==0)city.devotion=new int[14];
        if (sequence != null && !string.IsNullOrEmpty(sequence.id) && start.id == sequence.startId) {
            ValidateRun(city);
            var episode=Episode(city.run.episodeId);
            start = start.ForEpisode(episode);
        }
        if (city.edition != CitySave.Edition || city.version != CitySave.Schema ||
            city.layoutId != start.layoutId || city.landscapeId != start.landscapeId || city.landscapeRevision != start.landscapeRevision)
            throw new UnavailableCityContent(city.startId + " / " + city.landscapeId + " rev " + city.landscapeRevision);
        Require(start.difficulties.Contains(city.difficulty) &&
            (city.adventureId ?? "") == (start.adventureId ?? "") && (city.lessonId ?? "") == (start.lessonId ?? "") &&
            city.civilizationId == (start.mode=="saga" || start.mode=="refuge" ? "atlantean" : start.episode != null ? "mycenaean" : "aegean"), start.id + " save mode");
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
            Require((string.IsNullOrEmpty(road.key) || road.key=="avenue" || road.key=="block") &&
                road.length>0 && Math.Abs(road.dx)+Math.Abs(road.dz)==1,"Invalid road in "+start.id);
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

    public bool RecordResult(CitySave state) {
        var run = state.run;
        if (run.lifecycle != "active" || Episode(run.episodeId).objectives.Any(g => !run.active.fulfilled.Contains(g.id))) return false;
        var ordered = EpisodeOrderIds();
        int index = Array.IndexOf(ordered,run.episodeId);
        run.outcomes.Add(new EpisodeOutcome { episodeId=run.episodeId, choice=run.active.choice });
        run.nextEpisode = index+1 < ordered.Length ? ordered[index+1] : "";
        run.lifecycle = string.IsNullOrEmpty(run.nextEpisode) ? "ending" : "result";
        return true;
    }

    public void ValidateRun(CitySave city) {
        var run = city.run;
        var ids = EpisodeOrderIds();
        int index = Array.IndexOf(ids, run.episodeId);
        bool finished = run.lifecycle == "result" || run.lifecycle == "ending";
        Require(index >= 0 && run.sequenceId == sequence.id && run.campaignId == Episode(ids[index]).campaignId &&
            run.difficulty == city.difficulty && sequence.difficulties.Contains(run.difficulty) &&
            (finished || run.lifecycle == "active" || run.lifecycle == "failed") &&
            run.outcomes.Count == index + (finished ? 1 : 0) &&
            run.outcomes.Select(o => o.episodeId).SequenceEqual(ids.Take(run.outcomes.Count)), "Completed episode history");
        string next = finished && index+1 < ids.Length ? ids[index+1] : "";
        Require((run.nextEpisode ?? "") == next && (run.lifecycle == "ending") == (finished && index == ids.Length-1),
            "Episode successor and ending");
        foreach (var outcome in run.outcomes) {
            var decision = Episode(outcome.episodeId).objectives.SingleOrDefault(g => g.condition == "choice");
            Require(decision == null ? string.IsNullOrEmpty(outcome.choice) :
                outcome.choice == decision.decision || outcome.choice == decision.alternative, "Saved council decision");
        }
        var episode = Episode(run.episodeId);
        Require(episode.landing == !string.IsNullOrEmpty(run.departure) && (run.lifecycle != "failed" || episode.landing),
            "Landing checkpoint");
        if (episode.landing) {
            var home = Departure(run);
            Require(home.run.episodeId == ids[index-1] && home.run.lifecycle == "result" && home.difficulty == city.difficulty &&
                home.run.outcomes.Select(o => o.choice).SequenceEqual(run.outcomes.Take(index).Select(o => o.choice)),
                "Home history");
            var frozen=new CitySimulation(home,false);
            var cargo=frozen.Start.episode.objectives.Last();
            Require(cargo.condition=="sail" && home.run.active.reinforced==run.active.reinforced &&
                frozen.ProgressFor(cargo)>=CargoLoads(cargo,run.active),"Reserved supplies");
        }
    }

    static int CargoLoads(EpisodeObjective cargo,EpisodeState state) =>
        cargo.quantity+(state.reinforced ? CitySimulation.ReserveCargo : 0);

    static CitySave Departure(SequenceRun run) {
        var home = JsonUtility.FromJson<CitySave>(run.departure);
        Require(home?.run != null && string.IsNullOrEmpty(home.run.departure) && home.run.nextEpisode == run.episodeId,
            "Invalid departure");
        return home;
    }

    public CitySimulation Retreat(CitySave landing) {
        Require(landing.run.lifecycle == "failed" && Episode(landing.run.episodeId).landing, "Retreat after a failed landing");
        var home = Departure(landing.run);
        var run = home.run;
        run.outcomes.RemoveAt(run.outcomes.Count-1);
        run.active.reinforced=false;
        run.active.fulfilled.RemoveAt(run.active.fulfilled.Count-1);
        run.lifecycle = "active";
        run.nextEpisode = "";
        return new CitySimulation(home,false);
    }

    public CitySimulation OpenEpisode(string episodeId,string difficulty,CitySave previous = null) {
        var episode = Episode(episodeId);
        var start = Start(sequence.startId).ForEpisode(episode);
        var state = start.NewCity(difficulty);
        var run = state.run;
        run.sequenceId = sequence.id;
        if (previous != null) {
            state.saveName=previous.saveName;
            var prior = previous.run;
            bool retry = prior.lifecycle == "failed";
            Require(previous.difficulty == difficulty && (retry ? prior.episodeId == episodeId :
                prior.lifecycle == "result" && prior.nextEpisode == episodeId), "Episode transition");
            run.outcomes.AddRange(prior.outcomes);
            if (episode.landing) {
                // The departure city is frozen. Reserve the cargo until the successful homecoming.
                run.active.reinforced = prior.active.reinforced;
                run.departure = retry ? prior.departure : JsonUtility.ToJson(previous);
            } else if (episode.returning) {
                state = Departure(prior);
                var home = new CitySimulation(state,false);
                var cargo = home.Start.episode.objectives.Last();
                int loads=CargoLoads(cargo,state.run.active);
                Require(home.Withdraw(Array.IndexOf(CitySimulation.Goods,cargo.good),loads) == loads,
                    "Missing landing supplies");
                state.coins += 300;
                state.run = run;
            }
        }
        ValidateRun(state);
        var city=new CitySimulation(state,!episode.returning,start);
        if (episode.landing) {
            var cargo=Episode(Departure(run).run.episodeId).objectives.Last();
            Require(city.Deliver(Array.IndexOf(CitySimulation.Goods,cargo.good),cargo.quantity)==cargo.quantity,
                "Landing storage");
        }
        return city;
    }

    public void ValidateSequence() {
        Require(sequence != null && sequence.difficulties.SequenceEqual(RulesFile.Difficulties) &&
            new[]{sequence.travelTicks,sequence.fares,sequence.landingTicks}.All(a =>
                a.Length == sequence.difficulties.Length && a.All(v => v > 0)), "Campaign difficulty settings");
        Unique(campaigns.Select(c => c.id),"campaign");
        Unique(episodes.Select(e => e.id),"episode");
        Unique(sequence.campaigns,"ordered campaign");
        var ids = EpisodeOrderIds();
        Require(sequence.campaigns.Length == campaigns.Length && ids.Length == episodes.Length, "Campaign contents");
        Unique(ids,"ordered episode");
        SequenceEpisode previous = null;
        var decisions = new HashSet<string>();
        for (int i = 0; i < sequence.campaigns.Length; i++) {
            var campaign = Campaign(sequence.campaigns[i]);
            Require(campaign.sequenceId == sequence.id && !string.IsNullOrEmpty(campaign.ruler) && campaign.order == i+1 && campaign.episodes.Length > 0 &&
                (campaign.preceding ?? "") == (i == 0 ? "" : sequence.campaigns[i-1]),campaign.id + " progression");
            for (int j = 0; j < campaign.episodes.Length; j++) {
                var episode = Episode(campaign.episodes[j]);
                Require(episode.order == j+1 && episode.campaignId == campaign.id &&
                    episode.landing == (previous?.objectives.Last().condition == "sail") &&
                    episode.returning == (previous?.landing == true) &&
                    (!episode.returning || j>=2 && Episode(campaign.episodes[j-2]).layoutId == episode.layoutId),
                    episode.id + " progression");
                episode.layout = Read<CampaignLayout>("Layouts/" + episode.layoutId);
                var layout = episode.layout;
                Require(layout.id == episode.layoutId && layout.landscapeId == episode.landscapeId &&
                    layout.landscapeRevision == episode.landscapeRevision,episode.id + " opening");
                ValidateTerrain(new StartDefinition { id=episode.id, layout=layout, landscapeId=episode.landscapeId,
                    landscapeRevision=episode.landscapeRevision },RulesFile.Current.buildings.ToDictionary(r=>r.key));
                Unique(episode.objectives.Select(g=>g.id),"objective");
                Require(episode.objectives.Length > 0 && episode.objectives.Count(g=>g.condition=="choice")<=1,episode.id);
                foreach (var g in episode.objectives) {
                    bool local=CitySimulation.LocalGoal(g);
                    Require(local || g.condition=="choice" || new[]{"mission","sail","import","branch","control"}.Contains(g.condition)
                        && !string.IsNullOrEmpty(g.target) && !string.IsNullOrEmpty(g.good),g.id+" objective type");
                    Require(g.condition!="building" || RulesFile.Current.buildings.Any(b=>b.key==g.target),g.id+" building");
                    Require(g.quantity>0 && !string.IsNullOrWhiteSpace(g.remedy) && !string.IsNullOrWhiteSpace(g.label)
                        && (string.IsNullOrEmpty(g.good) || CitySimulation.Goods.Contains(g.good))
                        && (g.condition!="sail" || g==episode.objectives.Last() && !episode.landing)
                        && (g.condition!="branch" || decisions.Contains(g.decision) && CitySimulation.Goods.Contains(g.alternateGood)),
                        episode.id+" / "+g.id);
                    if (g.condition=="choice") {
                        Require(decisions.Add(g.decision) && decisions.Add(g.alternative), "Duplicate choice");
                    }
                }
                previous = episode;
            }
        }
        Require(previous != null && previous.objectives.Last().condition!="sail","Campaign ending");
    }

    public void Validate() {
        var rules = RulesFile.Current;
        rules.Validate();
        var normal=rules.buildings.ToDictionary(r=>r.key);
        var atlantis=AtlantisBook.Current;
        atlantis.Validate();
        for(int i=0;i<atlantis.maps.Length;i++)ValidateTerrain(atlantis.Start(i),normal);
        foreach (var start in starts.Where(s => s.mode != "campaign")) ValidateTerrain(start,normal);
        ValidateSequence();
    }
}
