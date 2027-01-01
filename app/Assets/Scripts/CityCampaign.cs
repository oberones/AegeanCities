using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public partial class CitySimulation {
    EpisodeState Active => data.run.active;
    CivilizationSequence Sequence => CampaignCatalogue.Current.sequence;
    int DifficultyIndex => Array.IndexOf(Sequence.difficulties,data.difficulty);
    public int MissionFare => data.hermesGift?0:Math.Max(0,Sequence.fares[DifficultyIndex]-
        ((HasTemple(5) || data.aresAid>0) && CurrentGoal!=null && OrderGood(CurrentGoal)=="Armor"?10:0));
    public int TravelTicks => Sequence.travelTicks[DifficultyIndex];
    public const int ReserveCargo = 2;
    public const int ReserveSteps = 900;
    public int LandingLimit => Sequence.landingTicks[DifficultyIndex] + (Active.reinforced ? ReserveSteps : 0);
    public bool QuarryBlocked => Start.episode?.id=="cadmus" && !Active.fulfilled.Contains("serpent");
    public EpisodeObjective CurrentGoal => Start.episode?.objectives.ElementAtOrDefault(Active.fulfilled.Count);
    public bool Alternate(EpisodeObjective goal) => goal.condition=="branch" &&
        !data.run.outcomes.Any(o=>o.choice==goal.decision);
    public string OrderLabel(EpisodeObjective goal) => Alternate(goal) ? goal.alternateLabel : goal.label;
    public string OrderGood(EpisodeObjective goal) => Alternate(goal) ? goal.alternateGood : goal.good;
    public string OrderHint(EpisodeObjective goal) => Alternate(goal) ? goal.alternateRemedy : goal.remedy;
    bool IsFixedPlot(Site site) => site!=null && (Saga!=null && (MonumentKey(site.key) ||
        Start.layout.sites.Any(p=>p.key==site.key && p.x==site.x && p.z==site.z && (site.key=="store" || site.key=="granary" || site.key=="trade")) ||
        site.Road && site.x==35 && site.z>=12 && site.z<=34) || Start.episode!=null &&
        (site.rule.episodeOnly || site.key=="trade" || site.key=="granary" || site.key=="store") &&
        Start.layout.sites.Any(p=>p.x==site.x && p.z==site.z && p.key==site.key));

    static bool Staffed(Site site) => site.net>=0 && !site.crewOffDuty && (JobsNeeded(site)==0 || site.workers>0);

    public int ProgressFor(EpisodeObjective goal) {
        switch (goal.condition) {
            case "population": return Population;
            case "building": return data.sites.Count(s=>s.key==goal.target && Staffed(s));
            case "sanctuary": return data.sites.Where(s=>IsSanctuary(s.key) && Staffed(s)).Select(s=>God(s.key)).Distinct().Count();
            case "choice": return 1;
            default: return data.goods[Array.IndexOf(Goods,OrderGood(goal))];
        }
    }

    public static bool LocalGoal(EpisodeObjective goal) => goal.condition=="population" ||
        goal.condition=="building" || goal.condition=="sanctuary";

    public string OrderBlock(EpisodeObjective goal) {
        if (goal==null || goal!=CurrentGoal || data.run.lifecycle!="active") return "Order closed";
        if (Active.remaining>0) return "Under way";
        if (goal.condition=="choice" || LocalGoal(goal)) return "";
        if (ProgressFor(goal)<goal.quantity) return "Need "+(goal.quantity-ProgressFor(goal))+" more "+OrderGood(goal);
        if (goal.condition=="sail") return "";
        if (data.coins<MissionFare) return "Raise "+(MissionFare-data.coins)+" more drachmas";
        if (!data.sites.Any(s=>s.key=="trade" && s.net>=0 && s.workers>0)) return "Staff a connected trading post";
        return "";
    }

    public bool Dispatch(string id,bool alternative=false) {
        var goal = CurrentGoal;
        if (goal==null || goal.id!=id || LocalGoal(goal) || OrderBlock(goal)!="") return false;
        if (goal.condition=="choice") {
            Active.choice = alternative ? goal.alternative : goal.decision;
            CompleteOrder(goal);
        } else if (goal.condition=="sail") {
            if (alternative && ProgressFor(goal)<goal.quantity+ReserveCargo) return false;
            Active.reinforced=alternative;
            CompleteOrder(goal);
        } else {
            Withdraw(Array.IndexOf(Goods,OrderGood(goal)),goal.quantity);
            data.coins-=MissionFare;
            data.hermesGift=false;
            Active.remaining=HasTemple(7)?Math.Max(1,TravelTicks*2/3):TravelTicks;
        }
        return true;
    }

    void CompleteOrder(EpisodeObjective goal) {
        Active.fulfilled.Add(goal.id);
        if (goal.condition=="import") {
            // Only the named Cretan ship grants the route and cargo. General purchases give no credit.
            data.goods[4]+=4;
            data.goods[9]+=4;
            RefreshStorage();
        }
        News=goal.result;
        sound?.Invoke(CityCue.Inspect);
    }

    void StepEpisode() {
        if (data.run.lifecycle!="active") return;
        var goal=CurrentGoal;
        if (goal==null) return;
        Active.elapsed++;
        if (Active.remaining>0) {
            if (--Active.remaining==0) CompleteOrder(goal);
        } else if (LocalGoal(goal) && ProgressFor(goal)>=goal.quantity) CompleteOrder(goal);
        if (Start.episode.landing && Active.elapsed>=LandingLimit && CurrentGoal!=null) {
            data.run.lifecycle="failed";
            Active.failure="The supply fleet sailed before we could finish. Unfinished order: "+OrderLabel(CurrentGoal)+".";
        }
    }

    void ValidateEpisodeState() {
        var goals=Start.episode.objectives;
        var run=data.run;
        bool finished=run.lifecycle=="result" || run.lifecycle=="ending";
        CampaignCatalogue.Require(Active.elapsed>=0 && Active.remaining>=0 && Active.remaining<=TravelTicks &&
            goals.Take(Active.fulfilled.Count).Select(g=>g.id).SequenceEqual(Active.fulfilled) &&
            (finished ? CurrentGoal==null : CurrentGoal!=null || run.lifecycle=="active") &&
            (Active.remaining==0 || CurrentGoal!=null && !LocalGoal(CurrentGoal) &&
                CurrentGoal.condition!="choice" && CurrentGoal.condition!="sail"),"Episode progress");
        if (Active.reinforced && !Start.episode.landing)
            CampaignCatalogue.Require(CurrentGoal==null && goals.Last().condition=="sail","Supply reserve");
        if (run.lifecycle=="failed")
            CampaignCatalogue.Require(Active.elapsed>=LandingLimit && CurrentGoal!=null,"Landing deadline");
        if (finished)
            CampaignCatalogue.Require(run.outcomes.Last().choice==Active.choice,"Recorded verdict");
        var choice=goals.Take(Active.fulfilled.Count).FirstOrDefault(g=>g.condition=="choice");
        CampaignCatalogue.Require(choice==null ? string.IsNullOrEmpty(Active.choice) :
            Active.choice==choice.decision || Active.choice==choice.alternative,"Council choice");
    }

    public readonly CampaignAdventure Adventure;
    public CampaignProgress ProgressRecord => data.progress;
    public CampaignChapter Chapter => Adventure?.episodes[data.episode];
    public bool Defeated => Adventure != null && ProgressRecord.lifecycle == "defeated";
    public static readonly string[] CampaignGoalKinds = {
        "route", "oil", "bronze", "armor", "receipt", "shipment", "food", "population", "fish", "wheat", "settled", "defense"
    };
    public int GoalAmount(CampaignGoal goal) {
        var p = ProgressRecord;
        switch (goal.kind) {
            case "route": return p.routes.Contains(goal.partner) ? 1 : 0;
            case "oil": return p.oilSold;
            case "bronze": return p.bronzeBought;
            case "armor": return p.armorMade;
            case "receipt": return p.kytheraReceived;
            case "shipment": return p.armorSent;
            case "food": return Food;
            case "population": return Population;
            case "fish": return p.fishServed;
            case "wheat": return p.wheatBought;
            case "settled": return Adventure.arrivals - p.waiting;
            case "defense": return p.raid == "repelled" ? 1 : 0;
            default: throw new ArgumentException(goal.kind);
        }
    }
    CampaignGoal Outstanding => Chapter.goals.FirstOrDefault(g => GoalAmount(g) < g.target);
    public bool CampaignReady => ProgressRecord.lifecycle == "active" && Outstanding == null;
    public bool BargainDue => Adventure?.id == "coastal-watch" && data.episode == 1;
    public double CityMonths => -(double)data.year * 12 + data.month + data.monthSeconds / 8.0;

    internal int MoveResidents(Site house, int capacity, int rate) {
        if(HasTemple(6) && capacity<house.people && house.net>=0)return 0;
        if (BargainDue) {
            int lost = Math.Min(house.displaced, Math.Max(0, house.people - capacity));
            house.displaced -= lost;
            house.people -= lost;
            ProgressRecord.waiting += lost;
            AssignDisplacedPassengers();
        }
        if (house.key == "house") {
            TrimReservations(house, Math.Max(0, capacity - house.people));
            if (capacity > house.people) return DispatchHousehold(house, capacity, rate);
        }
        int previous = house.people;
        if (BargainDue && house.key == "elite") {
            int admitted = Math.Min(UnreservedDisplaced, Math.Max(0, capacity - house.people));
            house.people += admitted;
            house.displaced += admitted;
            ProgressRecord.waiting -= admitted;
        }
        house.people = (int)Mathf.MoveTowards(house.people, capacity, rate);
        return Math.Max(0, house.people - previous);
    }

    public bool CoastalBattle => Adventure?.id == "coastal-watch" && ProgressRecord.raid == "fighting";

    public void CheckRaidDeadline() {
        if (Adventure?.id != "coastal-watch" || ProgressRecord.raid != "preparing" || CityMonths < ProgressRecord.deadline) return;
        var layout = Adventure.layout;
        ProgressRecord.raid = "fighting";
        data.raiders = Adventure.raiders;
        data.enemyHp = data.raiders * figures["Raider"].hp;
        data.combatTime = 0;
        data.invaderPlaced = true;
        data.invaderX = layout.landing.x;
        data.invaderZ = layout.landing.y;
        if (ProgressRecord.bargain == "sent" && !ProgressRecord.reliefDelivered) {
            data.companies.Add(new Company { id=29, affiliation="arcadian", kind="Hoplite", size=Adventure.reliefSize,
                hp=Adventure.reliefSize*figures["Hoplite"].hp, x=layout.inland.x, z=layout.inland.y,
                tx=layout.target.x, tz=layout.target.y });
            ProgressRecord.reliefDelivered = true;
            data.armyHp = data.companies.Sum(c => c.hp);
        }
        News = "The Sea Peoples have landed. Defend the harbor.";
    }

    void FinishRaid(string result) {
        ProgressRecord.raid = result;
        if (result == "repelled") {
            News = "The Sea Peoples have withdrawn. Restore food and housing at the harbor.";
        } else {
            ProgressRecord.lifecycle = "defeated";
            News = result == "sacked" ? "The Sea Peoples sacked the harbor." : "The last defending company fell.";
        }
    }

    void FoundStart() {
        var layout = Start.layout;
        data.progress = Adventure == null ? null : new CampaignProgress {
            lifecycle = "active", bargain = "undecided", raid = "dormant"
        };
        data.year = layout.year;
        data.month = layout.month;
        data.coins = layout.funds;
        data.cx = layout.cameraX;
        data.cz = layout.cameraZ;
        foreach (var road in layout.roads) {
            CampaignCatalogue.Require(Math.Abs(road.dx) + Math.Abs(road.dz) == 1 && road.length > 0, "Road direction");
            for (int i = 0; i < road.length; i++) {
                var tile = new Vector2Int(road.x+i*road.dx,road.z+i*road.dz);
                // Patrol gates replace an ordinary road when placed by hand.
                var site = PlaceFoundingSite("road",tile.x,tile.y);
                if (!string.IsNullOrEmpty(road.key)) {
                    site.key = road.key;
                    site.rule = rules[road.key];
                }
            }
        }
        foreach (var plot in layout.sites) {
            var site = PlaceFoundingSite(plot.key, plot.x, plot.z, plot.rotated);
            site.people = plot.people;
            site.level = plot.level;
            site.vendors = plot.vendors;
            site.health = 100;
            if (plot.key == "house" || plot.key == "elite") {
                bool estate = plot.key == "elite";
                CampaignCatalogue.Require(plot.level >= 0 && plot.level <= (estate ? 4 : 6), "Founding rank");
                int capacity = estate && plot.level == 0 ? 0 : housing[estate ? 6 + plot.level : plot.level].capacity;
                CampaignCatalogue.Require(plot.people >= 0 && plot.people <= capacity, "Founding occupants");
                site.awaitingHousehold = !estate && plot.people == 0;
                site.water = plot.people > 0 ? 12 : 0;
                if (plot.supplied && plot.people > 0) {
                    // Stagger past deliveries so households restock in different months.
                    int age = (plot.x + 3 * plot.z) % 8;
                    site.food = 12 - age;
                    site.fleece = site.oil = 16 - age;
                    site.culture = 36;
                    if (plot.philosophy) site.philosophy = 12 - age;
                    if (plot.athletics) site.athletics = 12 - age;
                    if (plot.theater) site.theater = 12 - age;
                }
            }
        }
        foreach (var stock in layout.stock) data.goods[Array.IndexOf(Goods,stock.good)] = stock.loads;
        Refresh();
        if (Adventure == null) return;
        CampaignCatalogue.Require(data.sites.All(s => s.net == data.sites[0].net), Adventure.id + " road access");
        string[] essential=Adventure.id=="broken-route" ?
            new[]{"house","wheat","granary","trade","store","armor","olive","grower","press","maintenance","tax"} :
            new[]{"house","granary","fish","market","palace","trade","store","well","gym","maintenance"};
        CampaignCatalogue.Require(essential.All(key=>data.sites.Any(s=>s.key==key)) &&
            layout.expansion.Any(s=>s.key=="house") && data.sites.Where(s=>s.key=="trade" || IsStorage(s)).All(s=>s.workers>0),
            Adventure.id+" municipal services");
        if(Adventure.id=="broken-route")CampaignCatalogue.Require(data.sites.Any(s=>s.key=="grower" && Nearby(s,"olive",8)) &&
            !data.sites.Any(s=>s.key=="bronze") && data.goods[7]==0,"Argolid metal and oil sources");
        if (Adventure.id == "coastal-watch") {
            CampaignCatalogue.Require(Population<40 && data.goods[12]==0 && layout.landing.x!=layout.inland.x &&
                data.sites.Any(s=>s.key=="fish" && s.workers>0) && data.sites.Any(s=>s.key=="market" && s.workers>0),
                "Messenian harbor sources");
        }
    }
    Site PlaceFoundingSite(string key, int x, int z, bool rotated = false) {
        if (rules[key].episodeOnly && Start.episode!=null) {
            CampaignCatalogue.Require(Start.layout.sites.Any(p=>p.key==key && p.x==x && p.z==z), "Campaign landmark");
        } else CampaignCatalogue.Require(CanPlace(key,x,z,rotated,out var why), Start.id + " " + key + " " + why);
        return Add(key,x,z,rotated);
    }

    public bool AdvanceCampaign(string bargain = null) {
        if (Adventure == null || !CampaignReady) return false;
        var p = ProgressRecord;
        if (BargainDue) {
            if (bargain != "sent" && bargain != "kept") return false;
            if (bargain == "sent") WithdrawFood(Chapter.goals.Single(g => g.kind == "food").target);
            p.bargain = bargain;
            p.settled = Adventure.arrivals - p.waiting;
            foreach (var house in data.sites) house.displaced = 0;
        }
        if (data.episode == Adventure.episodes.Length - 1) {
            p.ending = new CampaignResult { adventureId=Adventure.id, armor=p.armorSent, food=Food, housed=Population,
                bargain=p.bargain, defense=p.raid, relief=p.reliefDelivered };
            p.lifecycle = "victorious";
            data.won = true;
            sound?.Invoke(CityCue.Ending);
        } else {
            data.episode++;
            p.oilSold = p.bronzeBought = p.armorMade = p.wheatBought = p.fishServed = 0;
            if (Chapter.entry == "arrivals") {
                p.waiting = Adventure.arrivals;
                AssignDisplacedPassengers();
            }
            if (Chapter.entry == "warning") {
                p.raid = "preparing";
                p.integrity = Adventure.integrity;
                p.deadline = CityMonths + Adventure.warningMonths;
            }
            sound?.Invoke(CityCue.Chapter);
        }
        return true;
    }

    public bool DispatchArmor() {
        if (Adventure?.id!="broken-route" || data.episode!=2 || ProgressRecord.lifecycle!="active") return false;
        int target=Chapter.goals.Single(g=>g.kind=="shipment").target;
        if (ProgressRecord.armorSent==target) { News="The harbor already received its armor."; return false; }
        if (ProgressRecord.localArmorProduced < target) { News="Produce "+target+" armor in this city before dispatch."; return false; }
        if (data.goods[7]<target) { News="The harbor needs "+target+" armor. The city holds "+data.goods[7]+"."; return false; }
        ProgressRecord.armorSent=Withdraw(7,target);
        News="Dispatched "+target+" armor to the allied harbor.";
        return true;
    }

    internal void ValidateCampaign() {
        var p = data.progress;
        CampaignCatalogue.Require(p != null && p.routes != null && p.routes.Distinct().Count() == p.routes.Count &&
            p.routes.All(id => Adventure.partners.Any(partner => partner.id == id && partner.reveal <= data.episode)) &&
            (p.lifecycle == "active" || p.lifecycle == "victorious" || p.lifecycle == "defeated") &&
            data.won == (p.lifecycle == "victorious") && (!data.won || (data.episode == 2 && p.ending?.adventureId == Adventure.id)),
            "Inconsistent campaign progress");
        void Require(bool ok,string field) => CampaignCatalogue.Require(ok,"Inconsistent saved "+field);
        int episode=data.episode;
        bool coastal=Adventure.id=="coastal-watch";
        Require(new[]{p.oilSold,p.bronzeBought,p.armorMade,p.kytheraReceived,p.armorSent,p.wheatBought,p.fishServed,
                p.waiting,p.settled}.All(n=>n>=0),"campaign counters");
        Require(data.goods.All(n=>n>=0) && data.sites.All(h=>h.people>=0 && h.displaced>=0 && h.displaced<=h.people &&
            (h.displaced==0 || h.key=="house" || h.key=="elite")),"residents and goods");
        Require(!p.routes.Contains("arcadia") && (episode==0 || p.routes.Contains(coastal?"methone":"alashiya")),"opened trade partners");
        Require(p.kytheraReceived==0 || !coastal && episode==2 && p.routes.Contains("kythera"),"replacement trade");
        Require(coastal ? p.localArmorProduced == 0 :
            p.localArmorProduced >= p.armorMade && (long)p.armorSent + data.goods[7] <= p.localArmorProduced, "local armor receipts");
        Require(p.armorSent==0 || !coastal && episode==2 && p.armorSent==4,"armor dispatch");
        Require((episode==0 && !coastal || p.oilSold==0) && (!coastal && episode<2 || p.bronzeBought==0) &&
            (!coastal && episode==1 || p.armorMade==0) && (coastal && episode==0 || p.fishServed==0 && p.wheatBought==0),"episode receipts");
        Require(coastal ? p.fishLanded>=(long)data.goods[12]+p.fishServed : p.fishLanded==0,"local fish receipts");
        long displaced=data.sites.Sum(h=>(long)h.displaced);
        Require(BargainDue ? p.waiting+displaced==Adventure.arrivals : p.waiting==0 && displaced==0,"resettlement queue");
        bool finalCoast=coastal && episode==2;
        Require(finalCoast ? p.settled==Adventure.arrivals && (p.bargain=="sent" || p.bargain=="kept") :
            p.settled==0 && p.bargain=="undecided","provisions bargain");
        Require(data.companies.Select(c=>c.id).Distinct().Count()==data.companies.Count &&
            data.companies.All(c=>c.id>=0 && c.id<30 && figures.ContainsKey(c.kind) && c.size>0 && c.hp>0 &&
                c.hp<=(long)c.size*figures[c.kind].hp && WithinMap(c.x,c.z) && WithinMap(c.tx,c.tz) &&
                (c.id==29 ? c.affiliation=="arcadian" && p.reliefDelivered : string.IsNullOrEmpty(c.affiliation) || c.affiliation=="local")),"companies");
        Require(finalCoast ? new[]{"preparing","fighting","repelled","sacked","defenders-lost"}.Contains(p.raid) :
            p.raid=="dormant","raid stage");
        bool landed=finalCoast && p.raid!="preparing";
        Require(p.reliefDelivered==(landed && p.bargain=="sent") && (!p.engaged || landed) &&
            (!p.alliesEngaged || p.reliefDelivered && p.engaged) &&
            Defeated==(p.raid=="sacked" || p.raid=="defenders-lost"),"defense outcome");
        Require(finalCoast ? !double.IsNaN(p.deadline) && !double.IsInfinity(p.deadline) &&
            (landed ? p.deadline<=CityMonths+.00001 : p.deadline>=CityMonths-.00001 && p.deadline<=CityMonths+Adventure.warningMonths+.00001)
            && p.integrity>=0 && p.integrity<=Adventure.integrity : p.deadline==0 && p.integrity==0,"warning and harbor");
        bool attackers=landed && p.raid!="repelled";
        Require(attackers ? data.raiders==Adventure.raiders && data.enemyHp>0 &&
            data.enemyHp<=data.raiders*figures["Raider"].hp && data.invaderPlaced && WithinMap(data.invaderX,data.invaderZ) :
            data.raiders==0 && data.enemyHp==0 && !data.invaderPlaced,"invaders");
        Require(!finalCoast || ((p.integrity==0)==(p.raid=="sacked") &&
            (p.raid!="defenders-lost" || p.engaged && data.companies.Count==0)),"harbor loss");
        if(data.won){
            var e=p.ending;
            Require(e.food>=4 && (coastal ? p.raid=="repelled" && e.defense==p.raid && e.housed>=60 &&
                e.bargain==p.bargain && e.relief==p.reliefDelivered : e.armor==p.armorSent && p.armorSent==4 && p.kytheraReceived>0),"ending");
        }else Require(string.IsNullOrEmpty(p.ending?.adventureId),"unearned ending");
    }

    bool WithinMap(float x,float z) => x>=0 && z>=0 && x<land.width && z<land.depth;
}
