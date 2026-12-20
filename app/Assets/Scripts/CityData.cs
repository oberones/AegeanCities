using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[Serializable] public class BuildingRule {
    public string key,label,desc;
    public bool episodeOnly;
    public BuildingRule AtCost(int percent) {
        var row = (BuildingRule)MemberwiseClone();
        row.cost = Math.Max(1, (cost * percent + 50) / 100);
        return row;
    }
    public int w,h,group,cost,appeal,step,change,reach,jobs,fire,damage;
}
[Serializable] public class HouseRule {
    public string label;
    public int capacity,low,high,culture,water,food,fleece,oil,wine,armor,horses,education,soldiers,tax;
}
[Serializable] public class FigureRule {public string label;public int hp,attack,armor,missileArmor,missile,range,rate,speed;}
[Serializable] public class DifficultyRule {
    public string id;
    public int constructionPercent, workerPercent, vendorCost, immigration, riskLimit;
}

[Serializable] public class RulesFile {
    public const string Identifier = "aegean-coast-1";
    public static readonly string[] Difficulties = { "VeryEasy", "Easy", "Normal", "Hard", "Impossible" };
    public string id;
    public FigureRule[] figures;
    public BuildingRule[] buildings;
    public HouseRule[] houses;
    public DifficultyRule[] difficulties;
    public int[] taxRates, marketPrices;
    public int storageLimit, wheatHarvest, onionHarvest, carrotHarvest, catchYield, orchardYield, materialYield;
    static RulesFile current;
    public static RulesFile Current {
        get {
            if (current != null) return current;
            var asset = Resources.Load<TextAsset>("CityRules");
            if (asset == null) throw new System.IO.InvalidDataException("Missing CityRules.json");
            var rules = JsonUtility.FromJson<RulesFile>(asset.text);
            rules.Validate();
            current = rules;
            return rules;
        }
    }
    public void Validate() {
        void Require(bool valid, string entry) {
            if (!valid) throw new System.IO.InvalidDataException("CityRules.json: invalid " + entry);
        }
        Require(id == Identifier, "ruleset");
        Require(difficulties != null && difficulties.Select(d => d.id).OrderBy(x => x)
            .SequenceEqual(Difficulties.OrderBy(x => x)), "difficulty set");
        foreach (var d in difficulties)
            Require(d.constructionPercent > 0 && d.workerPercent >= 10 && d.workerPercent <= 92 &&
                d.vendorCost > 0 && d.immigration > 0 && d.riskLimit > 0, d.id);
        Require(buildings != null && buildings.Length > 0 &&
            buildings.Select(r => r.key).Distinct().Count() == buildings.Length, "building keys");
        foreach (var r in buildings)
            Require(!string.IsNullOrWhiteSpace(r.key) && !string.IsNullOrWhiteSpace(r.label) &&
                !string.IsNullOrWhiteSpace(r.desc) && r.w > 0 && r.h > 0 && r.group >= 0 && r.group < 5 &&
                r.cost > 0 && r.jobs >= 0 && r.fire >= 0 && r.damage >= 0 && r.reach >= 0, r.key);
        Require(houses?.Length == 11 && houses.All(h => !string.IsNullOrWhiteSpace(h.label) &&
            h.capacity > 0 && h.low <= h.high && h.soldiers >= 0 && h.soldiers <= 100 && h.tax >= 0), "housing tiers");
        var required = new[] { "Immigrant","Actor","Water Bearer","Peddler","Rabble","Hoplite","Horseman","Raider" };
        Require(figures != null && figures.Select(f => f.label).OrderBy(x => x).SequenceEqual(required.OrderBy(x => x))
            && figures.All(f => f.hp > 0 && f.speed > 0 && f.attack >= 0 && f.armor >= 0), "figure ratings");
        Require(taxRates?.Length == CitySimulation.TaxLabels.Length && taxRates.All(n => n >= 0 && n <= 100), "tax schedule");
        Require(marketPrices?.Length == CitySimulation.Goods.Length && marketPrices.All(n => n > 0), "commodity prices");
        Require(new[]{storageLimit,wheatHarvest,onionHarvest,carrotHarvest,catchYield,orchardYield,materialYield}.All(n=>n>0), "storage and production");
        MonumentCatalog.ValidateFootprints(buildings);
    }
}
[Serializable] public class Site {
    public string key; public int x,z,level,people,water,culture,food,fleece,oil,risk,wear,workers,net=-1,vendors,health;
    public bool rotated,crewOffDuty; public float progress;
    public int philosophy, athletics, theater;
    public int CulturalServices => (philosophy>0?1:0)+(athletics>0?1:0)+(theater>0?1:0);
    public bool awaitingHousehold;
    public int feastMutton, feastCups;
    public int feastFoodMarket; // Last food vendor to supply this home, stored as its tile index plus one.
    public bool feastMuttonStocked;
    public int displaced;
    public int refusedGoods;
    public int[] stored;
    [NonSerialized] public BuildingRule rule;
    public int W => rotated ? rule.h : rule.w;
    public int H => rotated ? rule.w : rule.h;
    public Vector2 Center => new Vector2(x+(W-1)*.5f,z+(H-1)*.5f);
    public bool Road => key=="road"||key=="avenue"||key=="block"||key=="bridge";
}
[Serializable] public class CitySave {
    public const string Edition = "aegean-standalone";
    public const int Schema = 4;
    public string slotRevision, layoutId;
    public SequenceRun run;
    public string edition, lessonId;
    public string civilizationId, adventureId, startId, landscapeId;
    public int landscapeRevision;
    public CampaignProgress progress;
    public int version = Schema;
    public float monthSeconds, stepSeconds, cx, cz, zoom = 13;
    public int coins, month, year, speed = 100, tax = 3;
    public string difficulty = "Normal";
    public int[] goods = new int[CitySimulation.Goods.Length];
    public List<Site> sites = new List<Site>();
    public List<int> cleared = new List<int>();
    public List<HouseholdJourney> households = new List<HouseholdJourney>();
    public int tutorialStep, wageAdjustment;
    public bool tutorialRoadConnected, tutorialHouseholdArrived, tutorialFoodDelivered, tutorialCompleted;
    public int[] laborPriorities = new int[CitySimulation.SectorNames.Length];
    public int[] favorChange;
    public int episode;
    public List<Company> companies = new List<Company>();
    public int[] bindings = new int[5];
    public int raiders, armyHp, enemyHp;
    public float invaderX, invaderZ, combatTime;
    public bool invaderPlaced, won;
    public int[] prayerMonths = new int[CitySimulation.Gods.Length];
    public int pendingBlessings;
}
public enum Land { Plain, Grass, Meadow, Wood, Rock, Water, Coast, Cliff, Outside }
[Serializable] public class LandscapeDefinition {
    public string id;
    public int revision, width, depth;
    public string[] terrain, elevation;
    public Vector2Int[] arrivals, approaches;
}

public class CityLand {
    public readonly int width, depth;
    public readonly Land[] cells;
    public readonly float[] height;
    public readonly Vector2Int[] arrivals, approaches;
    public int Index(int x, int z) => z * width + x;
    public bool Contains(int x, int z) => x >= 0 && z >= 0 && x < width && z < depth;
    public Land Get(int x, int z) => Contains(x,z) ? cells[Index(x,z)] : Land.Outside;
    public float Y(int x, int z) => Contains(x,z) ? height[Index(x,z)] : 0;
    public bool Buildable(int x, int z) {
        Land tile = Get(x,z);
        return tile == Land.Plain || tile == Land.Grass || tile == Land.Meadow || tile == Land.Coast;
    }
    public static float Hash(int x,int z,int seed=0) {
        unchecked { uint n=(uint)(x*374761393+z*668265263+seed*1442695); n=(n^(n>>13))*1274126177u;return (n^(n>>16))/4294967296f; }
    }

    public CityLand(string resource, int revision) {
        if (string.IsNullOrEmpty(resource)) throw new UnavailableCityContent("landscape");
        var asset = Resources.Load<TextAsset>("Landscapes/" + resource);
        if (asset == null) throw new UnavailableCityContent(resource);
        var grid = JsonUtility.FromJson<LandscapeDefinition>(asset.text);
        void Require(bool valid, string part) {
            if (!valid) throw new System.IO.InvalidDataException(resource + ": invalid " + part);
        }
        Require(grid != null && grid.id == resource && revision > 0 && grid.revision == revision, "landscape identity");
        width = grid.width;
        depth = grid.depth;
        Require(width >= 4 && width <= 512 && depth >= 4 && depth <= 512, "dimensions");
        Require(grid.terrain?.Length == depth && grid.elevation?.Length == depth, "row count");
        cells = new Land[width * depth];
        height = new float[cells.Length];
        const string symbols = ".gmtr~c#!";
        for (int z = 0; z < depth; z++) {
            Require(grid.terrain[z]?.Length == width && grid.elevation[z]?.Length == width, "row " + z);
            for (int x = 0; x < width; x++) {
                int terrain = symbols.IndexOf(grid.terrain[z][x]);
                int lift = grid.elevation[z][x] - '0';
                Require(terrain >= 0 && lift >= 0 && lift <= 9, "cell " + x + "," + z);
                cells[Index(x,z)] = (Land)terrain;
                height[Index(x,z)] = terrain == (int)Land.Water ? -.18f : lift * .25f;
            }
        }
        arrivals = grid.arrivals;
        approaches = grid.approaches;
        Require(arrivals != null && arrivals.Length > 0 && arrivals.Distinct().Count() == arrivals.Length, "arrivals");
        foreach (var entry in arrivals)
            Require(Buildable(entry.x,entry.y) && (entry.x == 0 || entry.y == 0 || entry.x == width-1 || entry.y == depth-1), "arrival on edge");
        Require(approaches != null && approaches.All(p => Contains(p.x,p.y) && Get(p.x,p.y) != Land.Outside), "approaches");
    }
}

[Serializable] public class Company {public int id,hp,size;public string kind, affiliation;public float x,z;public int tx,tz;public bool home; [NonSerialized] public Vector2 heading; [NonSerialized] public bool marching,engaged;}

[Serializable] public class CampaignProgress {
    public string lifecycle, bargain, raid;
    public List<string> routes = new List<string>();
    public int oilSold, bronzeBought, armorMade, localArmorProduced, kytheraReceived, armorSent, wheatBought, fishServed;
    public int waiting, settled, integrity, fishLanded;
    public double deadline;
    public bool engaged, reliefDelivered, alliesEngaged;
    public CampaignResult ending;
}

[Serializable] public class CampaignResult {
    public string adventureId, bargain, defense;
    public int armor, food, housed;
    public bool relief;
}

[Serializable] public class EpisodeInheritance {
    public string hera, relief, departure, cart;
    public List<string> sources = new List<string>();
}
[Serializable] public class EpisodeReceipt {
    public string orderId, recipient, cargo;
    public int quantity, tick;
}
[Serializable] public class EpisodeOutcome {
    public string episodeId, narrative;
    public EpisodeInheritance choices;
    public List<EpisodeReceipt> receipts;
}
[Serializable] public class EpisodeOrder {
    public string id, actor, cargo, source, destination, phase, mode, kitchen;
    public int quantity, index, travelTicks, ticksPerCell;
    public List<int> route = new List<int>();
    public int Cell => route[index];
}
[Serializable] public class WinterSite {
    public string place,key;
    public int x,z;
}
[Serializable] public class EpisodeBatch {
    public string place, cargo;
    public int quantity;
}
[Serializable] public class EpisodeState {
    public bool feastHousingStarted;
    public int feastHousingTier;
    public bool feastReserved, beacon, lamps, scouted, ridge, carriers, sown, seedExchange, milling, ground;
    public int integrity, watchCrew, assignedWorkers, lureUntil;
    public string neighborhood;
    public List<WinterSite> assignments = new List<WinterSite>();
    public List<string> fedCrews = new List<string>();
    public List<EpisodeBatch> stocks = new List<EpisodeBatch>();
    public int elapsed;
    public List<string> events = new List<string>();
    public List<string> closed = new List<string>();
    public List<string> fulfilled = new List<string>();
    public List<EpisodeOrder> orders = new List<EpisodeOrder>();
    public List<EpisodeReceipt> receipts = new List<EpisodeReceipt>();
    public EpisodeInheritance choices = new EpisodeInheritance();
    public string vow, creature, failure;
}
[Serializable] public class SequenceRun {
    public string sequenceId, campaignId, episodeId, difficulty, lifecycle, nextEpisode, finalAccount;
    public EpisodeInheritance entry = new EpisodeInheritance();
    public EpisodeState active = new EpisodeState();
    public List<EpisodeOutcome> outcomes = new List<EpisodeOutcome>();
}
