using System;
using System.Linq;
using UnityEngine;

[Serializable] public class EpisodeGoal { public int type,a,b,c; }
[Serializable] public class CityEvent { public string[] cast;public int id,kind,month,year,amount,resource,city,trigger;public bool onComplete; }
[Serializable] public class Episode { public string title,voice;public EpisodeGoal[] goals;public string[] allowed;public int[] gods;public CityEvent[] events;public bool nextColony; }
[Serializable] public class Neighbor { public string name;public int kind,x,y,favor,strength;public int[] buys,sells; }
[Serializable] public class Scenario { public int map,parent,year,funds;public Episode[] episodes;public Neighbor[] neighbors;public int[] prices; }
[Serializable] public class ScenarioFile { public Scenario[] items; }

public partial class CitySimulation {
    public Scenario Scenario;public static Scenario[] scenarios;
    public Episode Episode=>Scenario!=null&&Scenario.episodes.Length>0?Scenario.episodes[Mathf.Clamp(data.episode,0,Scenario.episodes.Length-1)]:null;
    public static readonly string[] Gods={"Zeus","Poseidon","Demeter","Apollo","Artemis","Ares","Aphrodite","Hermes","Athena","Hephaestus","Dionysus","Hades"};
    public static readonly int[] TaxRates={0,3,7,9,11,15,20};
    public static readonly string[] TaxLabels={"None","Very low","Low","Normal","High","Very high","Outrageous"};
    readonly int[,] sentiment={{7,4,3,2,1},{5,3,2,1,1},{3,1,1,0,0},{2,0,0,0,0},{0,0,-1,-2,-3},{-1,-2,-3,-4,-5},{-2,-4,-5,-6,-7}};
    public int TaxSentiment(){int d=Array.IndexOf(new[]{"VeryEasy","Easy","Normal","Hard","Impossible"},data.difficulty);return sentiment[data.tax,Mathf.Clamp(d,0,4)];}
    // Index in the original resource-price table for each city inventory slot.
    public static readonly int[] Codes={7,13,12,17,8,10,9,15,11,18,16,14,2,4,6,5,3,1};
    public static int Good(int code)=>Array.IndexOf(Codes,code&255);
    public static bool IsFood(int good)=>Array.IndexOf(FoodIds,good)>=0;
    public static bool IsSanctuary(string key)=>key=="temple"||key.StartsWith("god",StringComparison.Ordinal);
    public static int God(string key)=>key=="temple"?2:int.TryParse(key.Substring(3),out int id)?id:-1;
    public int Price(int good){
        var market=Scenario??scenarios[0];int p=market.prices[Codes[good]];return Mathf.Max(1,p+data.priceShift[Codes[good]]);
    }
    public int BuyPrice(int good)=>Price(good);
    public void LoadScenario(bool found){
        scenarios=CampaignCatalogue.Current.greek;
        Scenario=Adventure!=null||data.map<0?null:scenarios[data.map];
        InitDiplomacy();
        if(found&&Scenario!=null){data.year=Scenario.year;data.coins=Scenario.funds;}
        if(data.prayerMonths==null||data.prayerMonths.Length!=12)data.prayerMonths=new int[12];
        if(data.produced==null||data.produced.Length!=Goods.Length)data.produced=new int[Goods.Length];
        if(data.lastProduced==null||data.lastProduced.Length!=Goods.Length)data.lastProduced=new int[Goods.Length];
    }
    public bool Available(string key){
        if(Adventure!=null)return key=="clear" || Chapter.buildings.Contains(key);
        if(key=="clear"||!data.campaign||Episode==null)return true;
        if(IsSanctuary(key))return Episode.gods.Contains(God(key));
        if(key=="hall"&&Episode.goals.Any(g=>g.type==4||g.type==5))return true;
        return Episode.allowed.Contains(key);
    }
    public bool CanTrade(int good,bool buy){
        if(Adventure!=null)return false;
        if(Scenario==null||!data.campaign)return true;
        return data.treaties.Any(i=>i>=0&&i<Scenario.neighbors.Length&&(buy?Scenario.neighbors[i].sells:Scenario.neighbors[i].buys).Contains(Codes[good]));
    }
    public void Treaty(int i){
        if(Adventure!=null){News="Choose a named partner to open trade.";return;}
        if(data.treaties.Contains(i)){News="The route is already open.";return;}
        if(!data.sites.Any(s=>s.key=="trade"&&s.net>=0)){News="Connect a trading post to the city roads.";return;}
        if(!IsPartner(i))return;
        data.treaties.Add(i);News="Opened trade with "+Scenario.neighbors[i].name+".";
    }
    public void Expedition(int i){
        if(Adventure!=null){News="These partners receive trading ships.";return;}
        if(Scenario==null||i<0||i>=Scenario.neighbors.Length||data.subjects.Contains(i))return;
        var target=Scenario.neighbors[i];int strength=Mathf.Max(200,target.strength*12);
        int support=(data.pendingBlessings&(1<<5))!=0?240:0;
        if(data.armyHp<=0||data.armyHp+support<strength){News="Muster at least "+strength+" company strength to march on "+target.name+".";return;}
        data.pendingBlessings&=~(1<<5);int loss=Math.Max(0,strength-support)/3;foreach(var troop in data.companies){int hit=Math.Min(loss,troop.hp);troop.hp-=hit;loss-=hit;}data.companies.RemoveAll(c=>c.hp<=0);data.armyHp=data.companies.Sum(c=>c.hp);data.subjects.Add(i);if(!data.treaties.Contains(i))data.treaties.Add(i);
        News=target.name+" now pays tribute to your city.";
    }
    public string NameOf(int id)=>Adventure!=null && id>=0 && id<Adventure.partners.Length ? Adventure.partners[id].name : Scenario!=null&&id>=0&&id<Scenario.neighbors.Length?Scenario.neighbors[id].name:"a neighboring city";
    int ActiveGoalIndex {
        get{var goals=Episode?.goals;if(goals==null)return -1;for(int i=0;i<goals.Length;i++)if(Progress(goals[i],i)<Target(goals[i]))return i;return -1;}
    }
    public bool EpisodeReady=>Adventure != null ? CampaignReady : Episode!=null&&Episode.goals.Length>0&&ActiveGoalIndex<0&&!data.won;
    public int CurrentTarget=>Adventure != null ? Outstanding?.target ?? 1 : ActiveGoalIndex<0?1:Target(Episode.goals[ActiveGoalIndex]);
    public int CurrentValue=>Adventure != null ? (Outstanding == null ? 1 : GoalAmount(Outstanding)) : ActiveGoalIndex<0?1:Progress(Episode.goals[ActiveGoalIndex],ActiveGoalIndex);
    public string CurrentGoal=>Adventure != null ? (data.won ? "Adventure complete" : Defeated ? "Town lost" : Outstanding?.label ?? "Episode complete") : data.won?"Adventure complete":Episode==null||Episode.goals.Length==0?"Open play":ActiveGoalIndex<0?"Episode complete":Describe(Episode.goals[ActiveGoalIndex]);
    public int Target(EpisodeGoal g){
        switch(g.type){case 0:case 1:case 8:case 10:return g.a;case 2:return g.a==65535?Math.Max(1,g.c):1;case 3:case 6:case 9:case 14:return g.b;default:return 1;}
    }
    public int Progress(EpisodeGoal g,int slot){
        int good=Good(g.a);
        switch(g.type){
            case 0:return Population;case 1:return data.coins;
            case 2:return data.sites.Count(s=>IsSanctuary(s.key)&&(g.a==65535||God(s.key)==g.a));
            case 3:if(g.a==57)return data.sites.Count(s=>s.key=="wharf"&&s.workers>=100);if(g.a==13)return Math.Min(data.goods[11],Recruitable(true));return g.a==12?Math.Min(data.goods[7],Recruitable(true)):Recruitable(false);
            case 4:return data.quests;case 5:return data.slain;
            case 6:return good<0?0:Math.Max(data.produced[good],data.lastProduced[good]);
            case 7:return data.subjects.Contains(g.a)?1:0;
            case 8:return Math.Max(data.annualProfit,data.priorProfit);
            case 9:return data.sites.Where(s=>g.a<=8?s.key=="house"&&s.level>=g.a-2:s.key=="elite"&&s.level>=g.a-10).Sum(s=>s.people);
            case 10:return data.treaties.Count;case 14:return slot>=0&&slot<data.reserved.Length?data.reserved[slot]:0;default:return 0;
        }
    }
    public string Describe(EpisodeGoal g){
        int n=Target(g);int id=Good(g.a);string goods=id<0?(g.a&255)==19?"drachmas":"food":Goods[id].ToLowerInvariant();
        switch(g.type){
            case 0:return "Welcome "+n.ToString("N0")+" residents";case 1:return "Hold "+n.ToString("N0")+" drachmas";
            case 2:return g.a==65535?"Build "+n+" sanctuaries":"Honor "+Gods[Mathf.Clamp(g.a,0,11)]+" with a sanctuary";
            case 3:return "Support "+n+" "+(g.a==57?"triremes":g.a==13?"horsemen":g.a==12?"hoplites":"defenders");
            case 4:return "Complete the hero’s quest";case 5:return "Slay the invading monster";
            case 6:return "Produce "+n+" "+goods+" a year";case 7:return "Rule "+NameOf(g.a);case 8:return "Earn "+n+" in yearly trade profit";
            case 9:int rank=g.a<=8?g.a-2:6+g.a-10;return "House "+n+" in "+housing[Mathf.Clamp(rank,0,housing.Length-1)].label.ToLowerInvariant()+"s or better";
            case 10:return "Trade with "+n+" cities";case 14:return "Set aside "+n+" "+goods;default:return "Fulfill the episode objective";
        }
    }
    public void SetAside(int slot){
        var g=Episode.goals[slot];int good=Good(g.a);int need=Target(g)-data.reserved[slot];int count=0;
        if(good>=0){count=Withdraw(good,need);}
        else if((g.a&255)==19){count=Math.Min(need,Math.Max(0,data.coins));data.coins-=count;}
        else if((g.a&255)==21){count=WithdrawFood(need);}
        data.reserved[slot]+=count;News="Set aside "+count+" for this episode.";
    }
    public Action<string,Site,string> heroShown;
    public string EpisodeFigure(int kind){
        var events=Episode?.events;
        if(events==null)return null;
        var matches=events.Where(e=>e.kind==kind&&e.cast!=null&&e.cast.Length>0);
        var evt=matches.LastOrDefault(e=>data.eventsSeen.Contains(e.id))??matches.FirstOrDefault();
        return evt?.cast[0];
    }
    public void Petition(){
        if(!data.sites.Any(s=>s.key=="hall"&&s.net>=0)){News="Build a hero’s hall on a road.";return;}
        if(Population<160||Food<4||data.coins<200){News="The hero asks for 160 residents, 4 food loads and 200 drachmas.";return;}
        WithdrawFood(4);data.coins-=200;
        string hero=data.questHero??EpisodeFigure(4);
        if(data.monster>0)hero=CityCharacters.Slayer(data.monsterFigure??EpisodeFigure(26))??hero;
        if(hero!=null)heroShown?.Invoke(hero,data.sites.First(s=>s.key=="hall"&&s.net>=0),
            data.monster>0?"":"Celebrate");
        if(data.monster>0||Episode?.goals.Any(g=>g.type==5&&data.slain==0)==true){data.monster=0;data.monsterFigure=null;data.slain++;News="Your hero defeated the monster.";}else{data.quests++;News="Your hero returned from the quest.";}
    }
    public void FulfillRequest(){
        if(data.requestQty<=0)return;int r=data.requestKind;
        if(r==19){if(data.coins<data.requestQty){News="The treasury cannot meet the request.";return;}data.coins-=data.requestQty;}
        else if(r==20){if(!DispatchRelief(data.requestQty))return;}
        else if(r==21){if(Food<data.requestQty){News="More food is needed for the request.";return;}WithdrawFood(data.requestQty);}
        else{int g=Good(r);if(g<0||data.goods[g]<data.requestQty){News="More goods are needed for the request.";return;}Withdraw(g,data.requestQty);}
        CompleteRequest();News=r==20?"The relief companies are away for three months.":"The requested shipment has left the city.";
    }
    public void AdvanceCalendar(){
        if(Episode==null)return;data.episodeMonth++;ReturnRelief();
        foreach(var e in Episode.events){
            int due=Math.Max(1,e.year*12+e.month);
            if(e.onComplete||e.trigger==1||data.episodeMonth<due)continue;
            if(e.trigger==2){if((data.episodeMonth-due)%Math.Max(12,e.year*12)!=0)continue;}
            else{if(data.eventsSeen.Contains(e.id))continue;data.eventsSeen.Add(e.id);}
            Apply(e);
        }
        if(data.monster>0&&data.episodeMonth%3==0){WithdrawFood(1);data.coins-=15;}
    }
    void Apply(CityEvent e){
        int good=Good(e.resource),qty=Mathf.Clamp(e.amount,1,5000);string name=NameOf(e.city);
        switch(e.kind){
            case 1:data.requestKind=e.resource;data.requestSenderPlusOne=e.city+1;data.requestQty=qty;News=name+" requests "+qty+" "+RequestLabel+".";break;
            case 2:data.raiders=Mathf.Clamp(qty,2,12);data.enemyHp=data.raiders*figures["Non Player Greek Hoplite"].hp;data.invaderPlaced=false;News="An enemy company has reached the city.";break;
            case 4:data.questHero=e.cast?.FirstOrDefault();News="A god has entrusted the city with a quest. Open the adventure ledger.";break;
            case 23:
                if(good>=0){int delivered=Deliver(good,qty);News=name+" offered "+qty+" loads of "+Goods[good]+". Storage received "+delivered+".";}
                else if(e.resource==19){data.coins+=qty;News="A gift of "+qty+" drachmas arrived from "+name+".";}break;
            case 26:data.monster=1;data.monsterFigure=e.cast?.FirstOrDefault();News="A monster threatens the city. Petition a hero at the hall.";break;
            case 15:case 16:if(good>=0)data.priceShift[Codes[good]]+=(e.kind==15?1:-1)*Mathf.Min(qty,20);News="The price of imported goods has changed.";break;
            case 3:case 5:case 24:case 25:case 28:var site=data.sites.FirstOrDefault(s=>!s.Road&&s.key!="palace");if(site!=null){site.wear+=320;News="A disaster damaged the "+site.rule.label.ToLowerInvariant()+".";}break;
            case 27:Withdraw(0,data.goods[0]-data.goods[0]/2);News="An angry god has struck the harvest.";break;
            case 19:News="The council received a dispatch from "+name+".";break;
        }
    }
    public void EndEpisode(){
        if(!EpisodeReady)return;foreach(var e in Episode.events.Where(e=>e.onComplete))Apply(e);
        data.episode++;data.episodeMonth=0;data.eventsSeen.Clear();Array.Clear(data.reserved,0,data.reserved.Length);data.quests=data.slain=0;data.questHero=null;
        data.requestQty=0;if(data.episode>=Scenario.episodes.Length)data.won=true;sound?.Invoke(data.won?"campaign_victory":"mission_victory");
    }
}

public partial class CitySimulation {
    public sealed class Transfer {
        public Site origin, shelf, household;
        public int good, loads;
        public string source;
        public bool inbound;
        public string Description => household != null
            ? source + " served " + Goods[good].ToLowerInvariant() + " from " + shelf.rule.label + " (" + shelf.x + ", " + shelf.z +
                ") to the home at (" + household.x + ", " + household.z + ")."
            : loads + " " + Goods[good].ToLowerInvariant() + (inbound ? " from " : " sent to ") + source +
            (inbound ? " to " : " from ") + shelf.rule.label + " (" + shelf.x + ", " + shelf.z + ")";
    }
    public Transfer LastTransfer { get; private set; }
    readonly System.Collections.Generic.Dictionary<Site,Transfer> deliveries = new System.Collections.Generic.Dictionary<Site,Transfer>();
    public Transfer DeliveryAt(Site site) => deliveries.TryGetValue(site, out var transfer) ? transfer : null;
    void RecordTransfer(Site origin, Site shelf, int good, int loads, string source, bool inbound, Site household = null) {
        LastTransfer = new Transfer { origin=origin, shelf=shelf, good=good, loads=loads, source=source, inbound=inbound, household=household };
        deliveries[origin] = deliveries[shelf] = LastTransfer;
        if (household != null) deliveries[household] = LastTransfer;
    }
    public bool Visible(CampaignPartner p) => Adventure != null && data.episode >= p.reveal;
    public string RouteState(CampaignPartner p) {
        if (!Visible(p)) return "Undiscovered";
        if (p.transport=="land") return "Overland";
        if (!p.offers.Any(o => o.prices[data.episode] > 0)) return "Closed";
        if (ProgressRecord.raid=="fighting") return "Suspended during raid";
        return ProgressRecord.routes.Contains(p.id) ? "Open" : "Unopened";
    }
    public bool OpenRoute(string id) {
        var p = Adventure?.partners.FirstOrDefault(n => n.id==id);
        if (p == null || !Visible(p) || Defeated) return false;
        string state = RouteState(p);
        if (state == "Open") { News = p.name + " is already open."; return true; }
        if (state != "Unopened") { News = p.name + " · " + state; return false; }
        if (!data.sites.Any(s=>s.key=="trade" && s.net>=0)) { News="Connect a trading post to the city roads."; return false; }
        ProgressRecord.routes.Add(id);
        News = "Opened trade with " + p.name + ".";
        return true;
    }
    public int Quote(string id, int good, bool buy) {
        var p = Adventure?.partners.FirstOrDefault(n => n.id == id);
        if (p == null || !Visible(p) || Defeated || p.transport != "sea" || ProgressRecord.raid=="fighting") return 0;
        var offer = p.offers.FirstOrDefault(o => o.Good==good && o.buy==buy);
        return offer?.prices[data.episode] ?? 0;
    }
    public bool OrderTrade(string id, int good, bool buy, int displayed) {
        var partner = Adventure?.partners.FirstOrDefault(n => n.id==id);
        if (partner == null || !Visible(partner)) return false;
        int price = Quote(id,good,buy);
        if (price <= 0 || price != displayed) { News="Offer changed. Review the current quote for " + partner.name + "."; return false; }
        if (RouteState(partner)!="Open") { News="Open trade with " + partner.name + " first."; return false; }
        if (buy && data.coins<price) { News="Insufficient drachmas for this order."; return false; }
        var posts = data.sites.Where(s => s.key=="trade" && s.workers>0 && s.net>=0);
        News="Connect and staff a trading post.";
        foreach (var post in posts) {
            void Moved(Site shelf, int n) => RecordTransfer(post,shelf,good,n,partner.name,buy);
            int moved = buy ? Deliver(good,1,post.net,Moved) : Withdraw(good,1,post.net,Moved);
            if (moved == 0) {
                News = buy ? "The post needs connected, staffed storage accepting this load." : "No stock on this post’s road network.";
                continue;
            }
            int payment = buy ? -price : price;
            data.coins += payment;
            data.annualProfit += payment;
            data.tradeBalance += payment;
            if (id=="alashiya" && buy && good==6 && data.episode<=1) ProgressRecord.bronzeBought++;
            if (id=="alashiya" && !buy && good==3 && data.episode==0) ProgressRecord.oilSold++;
            if (id=="kythera" && buy && good==6 && data.episode==2) ProgressRecord.kytheraReceived++;
            if (id=="methone" && buy && good==0 && data.episode==0) ProgressRecord.wheatBought++;
            News = LastTransfer.Description + " · treasury " + (payment>0 ? "+" : "") + payment + " dr.";
            return true;
        }
        return false;
    }
}
