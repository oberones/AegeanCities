using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public partial class CitySimulation {
    public readonly StartDefinition Start;
    public CitySave data; public CityLand land;
    public readonly Dictionary<string, BuildingRule> rules=new Dictionary<string,BuildingRule>();
    public HouseRule[] housing;public Dictionary<string,FigureRule> figures;
    public Site[] grid;
    public static readonly Vector2Int[] Dirs={Vector2Int.right,Vector2Int.up,Vector2Int.left,Vector2Int.down};
    public readonly List<Walker> walkers=new List<Walker>();
    public readonly HashSet<Site> changed=new HashSet<Site>();
    public int Population,Jobs,Employed,roads,reach,MonthSerial,clock;
    public string News="The council has opened the city ledger.";
    public Action<string> sound;
    public static readonly string[] Goods={"Wheat","Fleece","Olives","Olive oil","Timber","Marble","Bronze","Armor","Grapes","Wine","Sculpture","Horses","Fish","Cheese","Onions","Carrots","Meat","Sea urchins"};
    public static readonly int[] FoodIds={0,12,13,14,15,16,17};
    public int Food=>FoodIds.Sum(i=>data.goods[i]);
    public class Walker {
        public string role;
        public Site source, destination;
        public Vector2Int pos, next, last;
        public List<Vector2Int> route;
        public int steps, lastServiceStep = -3, deliveredGoods;
        public float phase, service;
        public bool Resident => role == "house" || role == "elite";

        public string Activity {
            get {
                if (service > 0) {
                    switch (role) {
                        case "well": return "Giving water to a household";
                        case "healer": return "Treating residents";
                        case "maintenance": return "Inspecting a building";
                        case "college": return "Teaching philosophy";
                        case "gym": return "Coaching local athletes";
                        case "drama": return "Performing for residents";
                        case "market":
                            switch (deliveredGoods) {
                                case 1: return "Delivering food to a household";
                                case 2: return "Delivering fleece to a household";
                                case 4: return "Delivering olive oil to a household";
                                default: return "Delivering goods to a household";
                            }
                    }
                }
                if (destination == source && destination != null) return "Returning home";
                switch (destination?.key) {
                    case "well": return "Fetching water from the fountain";
                    case "market": return "Going to the agora for food";
                    case "podium": return "Going to the podium to teach";
                    case "stadium": return "Going to the stadium to compete";
                    case "theatre": return "Going to the theater to perform";
                }
                switch (role) {
                    case "house": case "elite": return "Strolling through the neighborhood";
                    case "well": return "Bringing water to nearby homes";
                    case "healer": return "Making house calls";
                    case "maintenance": return "Checking buildings for damage";
                    case "guard": case "tower": return "Patrolling the streets";
                    case "market": return source.vendors == 0 ? "Making the rounds for the agora" : "Visiting homes to offer goods";
                    default: return "Making the rounds for the " + source.rule.label.ToLowerInvariant();
                }
            }
        }
    }
    readonly DifficultyRule balance;
    int nextSpawn;
    public CitySimulation(CitySave state,bool found) : this(state,found,CampaignCatalogue.Current.Resolve(state)) { }
    internal CitySimulation(CitySave state,bool found,StartDefinition start) {
        Start = start;
        Adventure = Start.adventure;
        data=state;
        if(Start.mode=="saga") {
            CampaignCatalogue.Require(data.atlantis!=null,"Missing Atlantis progress");
            CheckAtlantis();
        } else data.atlantis=null;
        land=new CityLand(state.landscapeId,state.landscapeRevision);grid=new Site[land.cells.Length];
        RestoreCoast();
        var file = RulesFile.Current;
        balance = file.difficulties.Single(d => d.id == state.difficulty);
        foreach (var r in file.buildings) rules.Add(r.key,r.AtCost(balance.constructionPercent));
        if(Atlantean)rules["god1"].label="Poseidon’s Palace";
        figures = file.figures.ToDictionary(f => f.label);
        housing = file.houses;
        if (found) {
            InitDiplomacy();
            FoundStart();
            if (Lesson!=null) StockTutorialGranary();
        } else RestoreSites();
        if (Start.episode != null) {
            if (!found) ValidateEpisodeState();
        } else {
            CampaignCatalogue.Require(string.IsNullOrEmpty(data.run?.sequenceId),"Unexpected campaign run");
            data.run = null;
        }
        RestoreHouseholds();
        Refresh();
        if(found && Start.mode == "town"){for(int i=0;i<16;i++)Spawn();}
    }
    void RestoreSites() {
        void Require(bool condition, string detail) => CampaignCatalogue.Require(condition, "Invalid saved " + detail);
        ValidateTutorialProgress();
        Require(data.laborPriorities?.Length == SectorNames.Length && data.laborPriorities.All(n=>n>=0 && n<PriorityNames.Length)
            && data.wageAdjustment>=-2 && data.wageAdjustment<=2, "labor settings");
        Require(data.bindings?.Length == 5 && data.bindings.All(n=>n>=0 && n<(1<<30)), "company bindings");
        Require(data.favorChange?.Length == (Adventure?.partners.Length ?? 0) &&
            data.favorChange.All(n => n>=-50 && n<=50), "partner favor");
        Require(data.prayerMonths?.Length == Gods.Length && data.prayerMonths.All(n => n>=0 && n<=9) &&
            data.pendingBlessings>=0 && data.pendingBlessings<(1<<Gods.Length), "sanctuary state");
        Require(data.goods?.Length == Goods.Length && data.goods.All(n => n >= 0), "stock");
        Require(data.cx >= 0 && data.cx < land.width && data.cz >= 0 && data.cz < land.depth, "camera");
        Require(data.cleared.All(i => i >= 0 && i < grid.Length) && data.cleared.Distinct().Count() == data.cleared.Count, "land changes");
        foreach (int tile in data.cleared) {
            Require(land.cells[tile] == Land.Wood, "cleared woodland");
            land.cells[tile] = Land.Grass;
        }
        Require(data.companies != null && data.companies.All(c => c != null && c.id>=0 && c.id<30 &&
            (c.kind=="Rabble" || c.kind=="Hoplite" || c.kind=="Horseman") && c.size>=1 && c.size<=8 &&
            c.hp>0 && c.hp<=(long)c.size*figures[c.kind].hp && WithinMap(c.x,c.z) && WithinMap(c.tx,c.tz)) &&
            data.companies.Select(c=>c.id).Distinct().Count()==data.companies.Count &&
            data.armyHp==data.companies.Sum(c=>c.hp), "companies");
        Require(data.combatTime>=0 && data.combatTime<1 && data.raiders>=0 && data.enemyHp>=0 &&
            !float.IsInfinity(data.invaderX) && !float.IsInfinity(data.invaderZ) &&
            !float.IsNaN(data.invaderX) && !float.IsNaN(data.invaderZ), "raid state");
        int commonCapacity = housing.Take(7).Max(h=>h.capacity);
        int eliteCapacity = housing.Skip(7).Max(h=>h.capacity);
        var shelved = new long[Goods.Length];
        foreach (var site in data.sites) {
            Require(site != null && site.key != null && rules.ContainsKey(site.key), "building");
            site.rule = rules[site.key];
            Require(site.W > 0 && site.H > 0 &&
                land.Contains(site.x,site.z) && site.W <= land.width-site.x && site.H <= land.depth-site.z,
                site.key + " footprint");
            bool common = site.key == "house", elite = site.key == "elite", residence = common || elite;
            Require(site.people >= 0 && site.people <= (common ? commonCapacity : elite ? eliteCapacity : 0) &&
                site.displaced >= 0 && site.displaced <= site.people && (!site.awaitingHousehold || common && site.people==0) &&
                site.level >= 0 && site.level <= (elite ? 4 : common ? 6 : 0), site.key + " occupants");
            Require(site.vendors >= 0 && site.vendors <= (site.key=="market" ? 7 : 0) &&
                (!site.crewOffDuty || site.key=="wharf") && site.workers>=0 && site.workers<=JobsNeeded(site), site.key + " jobs");
            Require(site.health>=0 && site.health<=100 && site.risk>=0 && site.risk<balance.riskLimit &&
                site.wear>=0 && site.wear<balance.riskLimit && site.progress>=0 && !float.IsInfinity(site.progress), site.key + " condition");
            Require(site.water>=0 && site.water<=(residence ? 12 : 0) && site.food>=0 && site.food<=(residence ? 12 : 0) &&
                site.fleece>=0 && site.fleece<=(residence ? 16 : 0) && site.oil>=0 && site.oil<=(residence ? 16 : 0) &&
                site.culture>=0 && site.culture<=(residence ? 80 : 0) && new[]{site.philosophy,site.athletics,site.theater}
                    .All(n => n>=0 && n<=(residence ? 12 : 0)), site.key + " household services");
            for (int z = site.z; z < site.z + site.H; z++)
                for (int x = site.x; x < site.x + site.W; x++)
                    Require(At(x,z) == null && (land.Buildable(x,z) || site.key == "bridge" && land.Get(x,z)==Land.Water),
                        site.key + " tile");
            if (IsStorage(site)) {
                Require(site.stored?.Length == Goods.Length && site.stored.All(n => n >= 0 && n <= StorageLimit), "shelf");
                Require(site.refusedGoods>=0 && site.refusedGoods<(1<<Goods.Length), "storage orders");
                for (int i = 0; i < Goods.Length; i++) {
                    Require(Handles(site,i) || (site.stored[i] == 0 && (site.refusedGoods & (1<<i))==0), "warehouse commodity");
                    shelved[i] += site.stored[i];
                }
            } else Require((site.stored == null || site.stored.Length==0) && site.refusedGoods==0, site.key + " storage");
            Mark(site,site);
        }
        Require(!shelved.Where((n,i) => n > data.goods[i]).Any(), "stored loads");
        if (Adventure == null) {
            // Unity serializes an empty inline class even when the field was null.
            Require(data.episode == 0 && !data.won && (data.progress == null ||
                JsonUtility.ToJson(data.progress) == JsonUtility.ToJson(new CampaignProgress())), "mode progress");
            data.progress = null;
        }
    }
    public Site At(int x,int z)=>x<0||z<0||x>=land.width||z>=land.depth?null:grid[land.Index(x,z)];
    public Site Add(string key,int x,int z,bool rotated=false) {
        var s=new Site{key=key,x=x,z=z,rotated=rotated,rule=rules[key],health=100};
        data.sites.Add(s);Mark(s,s);changed.Add(s);arrivalMapDirty=true;return s;
    }
    void Mark(Site s,Site value){for(int z=s.z;z<s.z+s.H;z++)for(int x=s.x;x<s.x+s.W;x++)grid[land.Index(x,z)]=value;}
    public IEnumerable<Vector2Int> Perimeter(Site s) {
        for(int x=s.x;x<s.x+s.W;x++){yield return new Vector2Int(x,s.z-1);yield return new Vector2Int(x,s.z+s.H);}
        for(int z=s.z;z<s.z+s.H;z++){yield return new Vector2Int(s.x-1,z);yield return new Vector2Int(s.x+s.W,z);}
    }
    internal bool OpenRoad(int x,int z) => At(x,z)?.Road == true;
    public Vector2Int Gate(Site s){foreach(var p in Perimeter(s))if(OpenRoad(p.x,p.y))return p;return new Vector2Int(-1,-1);}
    public void Refresh(){
        roads=0;reach=0;int net=0;foreach(var s in data.sites)s.net=-1;
        var q=new Queue<Site>();
        foreach(var s in data.sites){
            if(!OpenRoad(s.x,s.z))continue;roads++;
            if(s.net>=0)continue;s.net=net;q.Enqueue(s);
            while(q.Count>0){var a=q.Dequeue();foreach(var dir in Dirs){var b=At(a.x+dir.x,a.z+dir.y);if(b!=null&&OpenRoad(b.x,b.z)&&b.net<0){b.net=net;q.Enqueue(b);}}}
            net++;
        }
        foreach(var s in data.sites.Where(s=>!s.Road)){var gate=Gate(s);s.net=At(gate.x,gate.y)?.net??-1;if(s.net>=0)reach++;}
        RefreshArrivalRoutes();
        ObserveTutorialRoad();
        Staff();
        RefreshStorage();
        foreach(var walker in walkers){
            var stop=walker.destination;
            if(stop==null)continue;
            if(At(stop.x,stop.z)==stop&&stop.net>=0&&stop.net==walker.source.net&&
               walker.route.All(p=>OpenRoad(p.x,p.y)))continue;
            walker.destination=null;walker.route=null;
        }
    }
    static int VendorJobs(Site s)=>s.key=="market"?2*((s.vendors&1)+((s.vendors>>1)&1)+((s.vendors>>2)&1)):0;
    public int VendorCost => balance.vendorCost;
    public bool InstallVendor(Site s,int bit) {
        if(s==null||s.key!="market"||(s.vendors&bit)!=0||data.coins<VendorCost)return false;
        data.coins-=VendorCost;s.vendors|=bit;Staff();News="A vendor has opened at the agora.";return true;
    }
    bool Nearby(Site s,string key,int range)=>data.sites.Any(o=>o.key==key&&Mathf.Abs(o.x-s.x)+Mathf.Abs(o.z-s.z)<=range);
    public sealed class LandClearance {
        public readonly HashSet<Site> sites = new HashSet<Site>();
        public readonly List<Vector2Int> woods = new List<Vector2Int>();
        public int Count => sites.Count + woods.Count;
        public int cost;
    }

    readonly LandClearance clearance = new LandClearance();

    public LandClearance PreviewClear(Vector2Int start, Vector2Int end) {
        clearance.sites.Clear();
        clearance.woods.Clear();
        var min = Vector2Int.Max(Vector2Int.zero, Vector2Int.Min(start, end));
        var max = Vector2Int.Min(new Vector2Int(land.width - 1, land.depth - 1), Vector2Int.Max(start, end));
        for (int z = min.y; z <= max.y; z++) {
            for (int x = min.x; x <= max.x; x++) {
                var site = At(x, z);
                if (!InDistrict(x,z) || IsFixedPlot(site)) continue;
                if (site != null) clearance.sites.Add(site);
                else if (land.Get(x, z) == Land.Wood) clearance.woods.Add(new Vector2Int(x, z));
            }
        }
        clearance.cost = clearance.Count * rules["clear"].cost;
        return clearance;
    }

    public bool ClearLand(Vector2Int start, Vector2Int end, out LandClearance targets, out string why) {
        targets = PreviewClear(start, end);
        if (targets.Count == 0) { why = "Nothing to clear here."; return false; }
        if (data.coins < targets.cost) { why = "Clearing this area needs " + targets.cost + " drachmas."; return false; }
        foreach (var site in targets.sites) RemoveSite(site);
        foreach (var tile in targets.woods) {
            int index = land.Index(tile.x, tile.y);
            land.cells[index] = Land.Grass;
            data.cleared.Add(index);
        }
        arrivalMapDirty = true;
        data.coins -= targets.cost;
        Refresh();
        sound?.Invoke(CityCue.Clear);
        why = "";
        return true;
    }

    public bool CanPlace(string key,int x,int z,bool rot,out string why){
        var r=rules[key];why="";int w=rot?r.h:r.w,h=rot?r.w:r.h;
        if(x<0||z<0||x+w>land.width||z+h>land.depth){why="Outside the city boundary";return false;}
        if(Saga!=null && (!InDistrict(x,z) || !InDistrict(x+w-1,z) ||
            !InDistrict(x,z+h-1) || !InDistrict(x+w-1,z+h-1))) {
            why="This district opens in a later era.";return false;
        }
        if (Start.episode?.id=="horse") {
            var yard=Start.layout.places.First(p=>p.id=="horse").gate;
            if (x<=yard.x+3 && x+w>yard.x-2 && z<=yard.y+1 && z+h>yard.y-1) {
                why="Reserved for the Trojan Horse"; return false;
            }
        }
        if(!Available(key)){why="Unavailable in this episode";return false;}
        if(data.coins<r.cost){why="Insufficient drachmas";return false;}
        if(key=="bridge"){
            if(land.Get(x,z)!=Land.Water||At(x,z)!=null||!Dirs.Any(d=>land.Buildable(x+d.x,z+d.y)||At(x+d.x,z+d.y)?.key=="bridge")){why="Extend a bridge from a clear shore";return false;}return true;
        }
        if(key=="clear"){if(At(x,z)==null&&land.Get(x,z)!=Land.Wood){why="Nothing to clear here";return false;}return true;}
        if(key=="block"||key=="avenue"&&At(x,z)?.Road==true){if(At(x,z)?.key!="road"){why="Choose an ordinary road";return false;}return true;}
        return FitsGround(land,key,x,z,w,h,(i,j)=>At(i,j)!=null,out why);
    }
    internal static bool FitsGround(CityLand land,string key,int x,int z,int w,int h,Func<int,int,bool> occupied,out string why) {
        why="";
        bool fertile=false,shore=false;
        for(int j=z;j<z+h;j++)for(int i=x;i<x+w;i++){
            if(occupied(i,j)){why="This site is occupied";return false;}
            if(!land.Buildable(i,j)){why=land.Get(i,j)==Land.Wood?"Clear the trees first":"Choose buildable ground";return false;}
            if(Mathf.Abs(land.Y(i,j)-land.Y(x,z))>.1f){why="Choose level ground";return false;}
            fertile|=land.Get(i,j)==Land.Meadow;
            foreach(var d in Dirs)shore|=land.Get(i+d.x,j+d.y)==Land.Water;
        }
        if((key=="wheat"||key=="carrot"||key=="onion"||key=="pasture"||key=="goat")&&!fertile){why="Needs fertile meadow";return false;}
        if((key=="fish"||key=="urchin"||key=="wharf")&&!shore){why="Needs the shoreline";return false;}return true;
    }
    public bool Place(string key,int x,int z,bool rot,out string why) {
        if (key == "clear") {
            var tile = new Vector2Int(x, z);
            return ClearLand(tile, tile, out _, out why);
        }
        if(!CanPlace(key,x,z,rot,out why))return false;
        var old=At(x,z);if(old!=null)RemoveSite(old);
        var site = Add(key,x,z,rot);
        site.awaitingHousehold = key == "house";
        data.coins-=rules[key].cost;Refresh();sound?.Invoke(CityCue.Build);return true;
    }
    public bool Has(Site s,string key)=>s.net>=0&&data.sites.Any(o=>o.key==key&&o.net==s.net&&(o.rule.jobs==0||o.workers>0));
    public int Appeal(Site h){
        int result=0;foreach(var s in data.sites){
            var r=s.rule;if(r.appeal==0)continue;
            int d=Mathf.Max(Mathf.Max(s.x-h.x-h.W+1,h.x-s.x-s.W+1),Mathf.Max(s.z-h.z-h.H+1,h.z-s.z-s.H+1));
            if(d<=r.reach){int val=r.appeal+Mathf.Max(0,d-1)/Mathf.Max(1,r.step)*r.change;result+=r.appeal>0?Mathf.Max(0,val):Mathf.Min(0,val);}
        }return result;
    }
    public void TickMonth(){
        if(Defeated || Saga?.Flood==true)return;
        MonthSerial++;data.month++;if(data.month>=12){data.month=0;data.year--;}
        foreach(var s in data.sites.ToArray()){
            if (s.awaitingHousehold) {
                MonthlyResidents(s, s.net >= 0 ? housing[0].capacity : 0, ImmigrationRate);
                continue;
            }
            if(s.key=="house"){
                var level=housing[s.level];int appeal=Appeal(s);
                var next=housing[Math.Min(s.level+1,6)];
                bool can=appeal>=level.high&&(!Needs(next.food)||s.food>0)&&(!Needs(next.water)||s.water>0)&&(!Needs(next.fleece)||s.fleece>0)&&(!Needs(next.oil)||s.oil>0)&&s.culture>=next.culture
                    &&(next.culture<housing[4].culture||s.CulturalServices>=2);
                if(s.net>=0&&s.level<6&&can){s.level++;changed.Add(s);}
                else if(s.level>0&&(appeal<level.low||s.net<0||(housing[s.level-1].food>0&&s.food==0))){s.level--;changed.Add(s);}
                int cap=s.net<0?0:housing[s.level].capacity;
                MonthlyResidents(s,cap,ImmigrationRate);
                s.health=Mathf.Clamp(s.health+(s.water>0&&s.food>0?2:-3),0,100);s.water=Math.Max(0,s.water-1);s.food=Math.Max(0,s.food-1);s.fleece=Math.Max(0,s.fleece-1);s.oil=Math.Max(0,s.oil-1);s.culture=Math.Max(0,s.culture-3);
                if(Has(s,"tax"))data.coins+=s.people*TaxRates[data.tax]*housing[s.level].tax*(HasTemple(11)?125:100)/10000;
            }
            if(s.key=="house"||s.key=="elite"){
                s.philosophy=Math.Max(0,s.philosophy-1);
                s.athletics=Math.Max(0,s.athletics-1);
                s.theater=Math.Max(0,s.theater-1);
            }
            if(s.key=="elite"){
                int e=s.level,appeal=Appeal(s);
                if(s.level>0&&(s.net<0||appeal<housing[6+s.level].low||s.food==0||s.oil==0||s.fleece==0))s.level--;
                else if(s.net>=0&&s.level<4){
                    HouseRule next=housing[7+s.level];
                    if(appeal>=(s.level==0?next.low:housing[6+s.level].high)&&s.culture>=next.culture&&s.food>0&&s.oil>0&&s.fleece>0&&
                       (next.wine==0||AvailableLoads(9,s.net)>0)&&(next.armor==0||AvailableLoads(7,s.net)>0)&&(next.horses==0||AvailableLoads(11,s.net)>0)&&
                       (next.education==0||Has(s,"college")))s.level++;
                }
                if(e!=s.level)changed.Add(s);if(s.level>0&&Has(s,"tax"))data.coins+=s.people*TaxRates[data.tax]*housing[6+s.level].tax/100;int cap=s.level>0?housing[6+s.level].capacity:0;MonthlyResidents(s,s.net<0?0:cap,4);
                s.food=Math.Max(0,s.food-1);s.water=Math.Max(0,s.water-1);s.fleece=Math.Max(0,s.fleece-1);s.oil=Math.Max(0,s.oil-1);
            }
            if(s.workers>0 && !MonumentKey(s.key)){
                float labor=(float)s.workers/Math.Max(1,JobsNeeded(s));
                ProduceGoods(s,labor);
            }
            if (IsFixedPlot(s)) continue;
            if(!HasTemple(9))s.risk+=s.rule.fire;s.wear+=s.rule.damage;
            if(s.risk >= balance.riskLimit||s.wear >= balance.riskLimit){News=s.rule.label+" was lost to "+(s.risk >= balance.riskLimit?"fire.":"collapse.");RemoveSite(s);sound?.Invoke(CityCue.Clear);}
        }
        Refresh();
        data.coins-=MonthlyPayroll;
        MonthOfFaith();
    }

    void ProduceGoods(Site s,float labor) {
        if(Chimera && !HasTemple(3) && (s.key=="wheat" || s.key=="onion" || s.key=="carrot"))return;
        s.progress+=labor;
        int good=-1,amount=0;
        switch(s.key){
            case "wheat":if(data.month==6){good=0;amount=RulesFile.Current.wheatHarvest;}break;
            case "onion":if(data.month==3){good=14;amount=RulesFile.Current.onionHarvest;}break;
            case "carrot":if(data.month==9){good=15;amount=RulesFile.Current.carrotHarvest;}break;
            case "fish":good=12;amount=RulesFile.Current.catchYield;break;
            case "sheep":if(Nearby(s,"pasture",8)){good=1;amount=RulesFile.Current.materialYield;}break;
            case "grower":if(Nearby(s,"grape",8)&&(!Nearby(s,"olive",8)||data.month%2==0)){good=8;amount=RulesFile.Current.orchardYield;}else if(Nearby(s,"olive",8)){good=2;amount=RulesFile.Current.orchardYield;}break;
            case "wine":if(AvailableLoads(8,s.net)>0){good=9;amount=1;}break;
            case "sculpture":if(AvailableLoads(6,s.net)>0){good=10;amount=1;}break;
            case "ranch":if(FoodIds.Any(i=>AvailableLoads(i,s.net)>0)){good=11;amount=1;}break;
            case "dairy":if(Nearby(s,"goat",8)){good=13;amount=RulesFile.Current.materialYield;}break;
            case "hunt":if(NearLand(s,Land.Wood)){good=16;amount=RulesFile.Current.materialYield;}break;
            case "urchin":good=17;amount=RulesFile.Current.materialYield;break;
            case "mint":if(NearLand(s,Land.Rock))data.coins+=Mathf.RoundToInt((HasTemple(11)?65:50)*labor);break;
            case "press":if(AvailableLoads(2,s.net)>0){good=3;amount=1;}break;
            case "timber":if(NearLand(s,Land.Wood)){good=4;amount=RulesFile.Current.materialYield;}break;
            case "quarry":if(!QuarryBlocked && (NearLand(s,Land.Rock)||NearLand(s,Land.Cliff))){good=5;amount=RulesFile.Current.materialYield;}break;
            case "bronze":if(NearLand(s,Land.Rock)){good=6;amount=1;}break;
            case "armor":if(AvailableLoads(6,s.net)>0){good=7;amount=1;}break;
        }
        if(good>=0&&s.progress>=1){
            int added=Deliver(good,amount+TempleYield(s.key),s.net, Adventure == null ? (Action<Site,int>)null :
                (shelf,loads) => RecordTransfer(s, shelf, good, loads, s.rule.label, true));
            if(added>0){
                if (Adventure?.id=="coastal-watch" && good==12) ProgressRecord.fishLanded+=added;
                if (Adventure?.id=="broken-route" && good==7) {
                    ProgressRecord.localArmorProduced += added;
                    if (data.episode==1) ProgressRecord.armorMade += added;
                }
                if(good==3)Withdraw(2,1,s.net);
                if(good==7||good==10)Withdraw(6,1,s.net);
                if(good==9)Withdraw(8,1,s.net);
                if(good==11)WithdrawFood(1,s.net);
                s.progress=0;
            }
        }
    }
    bool NearLand(Site s,Land t){for(int x=s.x-5;x<=s.x+s.W+5;x++)for(int z=s.z-5;z<=s.z+s.H+5;z++)if(land.Get(x,z)==t)return true;return false;}
    bool Needs(int value)=>value>0;
    public int GoalTarget => Adventure == null ? 0 : Outstanding?.target ?? 1;
    public int GoalValue => Adventure == null ? 0 : Outstanding == null ? 1 : GoalAmount(Outstanding);
    public string GoalName => Saga!=null?IslandObjective:Start.episode != null ? (CurrentGoal == null ?
        "Review the episode result" : OrderLabel(CurrentGoal)) : Lesson!=null ? TutorialObjective : Adventure == null ? "Open play" : data.won ? "Adventure complete" :
        Defeated ? "Town lost" : Outstanding?.label ?? "Episode complete";
    public bool Trade(int good,bool buy){
        var networks=data.sites.Where(s=>s.key=="trade"&&s.net>=0&&s.workers>0).Select(s=>s.net).Distinct().ToArray();
        if(networks.Length==0){News="Build and staff a connected trading post.";return false;}
        int price=buy?(data.hermesGift?0:BuyPrice(good)):Price(good);
        if(!CanTrade(good,buy)){News="Open a route to a city trading this good.";return false;}
        if(buy&&data.coins<price){News="Insufficient drachmas.";return false;}
        if(!networks.Any(net=>(buy?Deliver(good,1,net):Withdraw(good,1,net))==1)){
            News=buy?"No staffed storage on the trade route can accept this load.":"No stock on the trade route to export.";return false;
        }
        if(buy)data.hermesGift=false;
        int payment=buy?-price:price;
        data.coins+=payment;
        News=(buy?"Bought":"Sold")+" one load of "+Goods[good].ToLowerInvariant()+".";return true;}
    public void Walk(float dt){
        if(Saga!=null) {
            StepIsland();
            if(Saga.Flood || Saga.failed)return;
        }
        if(Defeated)return;
        if (Start.episode != null) { StepEpisode(); if (data.run.lifecycle=="failed") return; }
        StepHouseholds(dt);StepCompanies(dt);clock++;if(++nextSpawn>=12){nextSpawn=0;Spawn();}
        for(int i=walkers.Count-1;i>=0;i--){var w=walkers[i];w.service=Mathf.Max(0,w.service-dt);w.phase+=dt*FigureSpeed(figures[w.role=="well"?"Water Bearer":w.role=="college"?"Actor":"Peddler"]);
            if(w.phase<1)continue;w.phase-=1;w.last=w.pos;w.pos=w.next;w.steps++;
            if(Serve(w,out int deliveredGoods)&&w.steps-w.lastServiceStep>=3){w.service=1;w.lastServiceStep=w.steps;w.deliveredGoods=deliveredGoods;}
            if(At(w.pos.x,w.pos.y)?.Road!=true){walkers.RemoveAt(i);continue;}
            if(w.destination!=null&&w.route.Count==0){
                if(w.Resident){
                    if(w.destination==w.source||w.pos==Gate(w.source)||!SetDestination(w,w.source)){walkers.RemoveAt(i);continue;}
                }else w.destination=null;
            }
            if(w.steps>=48&&!(w.Resident&&w.destination!=null)){walkers.RemoveAt(i);continue;}
            if(w.route!=null&&w.route.Count>0){w.next=w.route[0];w.route.RemoveAt(0);continue;}
            var choices=Dirs.Select(d=>w.pos+d).Where(p=>OpenRoad(p.x,p.y)&&At(p.x,p.y).key!="block").ToList();
            if(choices.Count>1)choices.Remove(w.last);
            if(choices.Count==0){walkers.RemoveAt(i);continue;}
            w.next=choices[UnityEngine.Random.Range(0,choices.Count)];
        }
    }
    void Spawn(){
        if(walkers.Count>=Mathf.Clamp(data.sites.Count/3,3,95))return;
        var eligible=data.sites.Where(s=>s.net>=0&&(s.workers>0||s.key=="house"&&s.people>0)&&!walkers.Any(w=>w.source==s)).ToList();
        if(eligible.Count==0)return;
        walkers.Add(CreateWalker(eligible[UnityEngine.Random.Range(0,eligible.Count)]));
    }
    internal Walker CreateWalker(Site source){
        var gate=Gate(source);
        var w=new Walker{source=source,role=source.key,pos=gate,last=gate,next=gate,phase=UnityEngine.Random.value};
        if(w.Resident){
            // Household errands animate visits. Water bearers and peddlers still handle the city's supplies.
            bool wantWater=source.water==source.food?UnityEngine.Random.value<.5f:source.water<source.food;
            var providers=data.sites.Where(s=>s.net==source.net&&s.workers>0&&
                (s.key=="well"||s.key=="market"&&(s.vendors&1)!=0&&FoodIds.Any(i=>AvailableLoads(i,s.net)>0)));
            var stop=providers.OrderByDescending(s=>(s.key=="well")==wantWater)
                .ThenBy(s=>Math.Abs(source.x-s.x)+Math.Abs(source.z-s.z)).FirstOrDefault();
            if(stop!=null)SetDestination(w,stop);
        }else{
            string venue=source.key=="college"?"podium":source.key=="gym"?"stadium":source.key=="drama"?"theatre":null;
            if(venue!=null){
                var stop=data.sites.FirstOrDefault(s=>s.key==venue&&s.net==source.net);
                if(stop!=null)SetDestination(w,stop);
            }
        }
        return w;
    }
    bool SetDestination(Walker w,Site destination){
        var goal=Gate(destination);
        var path=Path(w.pos,goal);
        if(w.pos!=goal&&path.Count==0)return false;
        w.route=path;w.destination=destination;
        return true;
    }
    List<Vector2Int> Path(Vector2Int a,Vector2Int b){
        var prev=new Dictionary<Vector2Int,Vector2Int>{{a,a}};var q=new Queue<Vector2Int>();q.Enqueue(a);
        while(q.Count>0&&!prev.ContainsKey(b)){var cur=q.Dequeue();foreach(var d in Dirs){var p=cur+d;if(OpenRoad(p.x,p.y)&&!prev.ContainsKey(p)){prev[p]=cur;q.Enqueue(p);}}}
        var path=new List<Vector2Int>();if(!prev.ContainsKey(b))return path;for(var p=b;p!=a;p=prev[p])path.Add(p);path.Reverse();return path;
    }
    bool Serve(Walker w,out int deliveredGoods){
        deliveredGoods=0;
        bool served=false;
        foreach(var d in Dirs){var house=At(w.pos.x+d.x,w.pos.y+d.y);if(house==null||house.Road||house.awaitingHousehold)continue;
            if(w.role=="maintenance"){house.risk=house.wear=0;served=true;continue;}
            if(house.key!="house"&&house.key!="elite")continue;
            if(w.role=="well"){house.water=12;served=true;}
            bool culture=false;
            if(w.role=="college"&&Has(w.source,"podium")){house.philosophy=12;culture=true;}
            if(w.role=="gym"){house.athletics=12;culture=true;}
            if(w.role=="drama"&&Has(w.source,"theatre")){house.theater=12;culture=true;}
            if(culture){house.culture=Mathf.Min(80,house.culture+18);served=true;}
            if(w.role=="healer"){house.health=100;served=true;}
            if(w.role=="market"){
                if(ServeHouseholdFood(w.source,house)){house.food=12;served=true;deliveredGoods|=1;}
                if((w.source.vendors&2)!=0&&house.fleece<3&&Withdraw(1,1,w.source.net)>0){house.fleece=16;served=true;deliveredGoods|=2;}
                if((w.source.vendors&4)!=0&&house.oil<3&&Withdraw(3,1,w.source.net)>0){house.oil=16;served=true;deliveredGoods|=4;}
            }
        }
        return served;
    }

    // Read the same road network and staffed shelves that production uses.
    internal string GuideNeed(Site site) {
        if (site == null) return "Missing from the city";
        if (site.net < 0) return "Needs road access";
        if (JobsNeeded(site) > 0 && site.workers == 0) return "Needs workers";
        switch (site.key) {
            case "house": case "elite": return site.people == 0 ? "Awaiting residents" : null;
            case "market":
                if ((site.vendors & 1) == 0) return "Needs a food vendor";
                if (!FoodIds.Any(i => AvailableLoads(i,site.net) > 0)) return "Needs food on this road";
                if ((site.vendors & 2) == 0) return "Needs a fleece vendor";
                if ((site.vendors & 4) == 0) return "Needs an oil vendor";
                break;
            case "fish": if (!Has(site,"granary")) return "Needs a staffed granary"; break;
            case "grower": if (!Nearby(site,"olive",8) && !Nearby(site,"grape",8)) return "Needs groves or vines nearby"; break;
            case "sheep": if (!Nearby(site,"pasture",8)) return "Needs sheep nearby"; break;
            case "press": if (AvailableLoads(2,site.net) == 0) return "Waiting for olives"; break;
            case "wine": if (AvailableLoads(8,site.net) == 0) return "Waiting for grapes"; break;
            case "bronze": if (!NearLand(site,Land.Rock)) return "Needs rocky ground nearby"; break;
            case "armor": case "sculpture": if (!HasBronze(site)) return "Waiting for bronze"; break;
            case "college": if (!Has(site,"podium")) return "Needs a staffed podium"; break;
            case "drama": if (!Has(site,"theatre")) return "Needs a staffed theater"; break;
        }
        return null;
    }
}
