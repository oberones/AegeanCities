using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public partial class CitySimulation {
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
    int nextSpawn;
    public CitySimulation(CitySave state,bool found) {
        Adventure = CampaignCatalogue.Current.Resolve(state, found || state.version == 1);
        data=state;land=new CityLand(state.map);grid=new Site[land.size*land.size];
        var file=JsonUtility.FromJson<RulesFile>(Resources.Load<TextAsset>("CityRules").text);
        foreach(var r in file.buildings.Where(r=>r.difficulty==state.difficulty))rules[r.key]=r;
        figures=file.figures.Where(f=>f.difficulty==state.difficulty).ToDictionary(f=>f.label);
        housing=file.houses.Where(r=>r.difficulty==state.difficulty).ToArray();
        foreach(int i in state.cleared) if(i>=0&&i<land.cells.Length)land.cells[i]=Land.Grass;
        if(data.goods==null||data.goods.Length<Goods.Length)Array.Resize(ref data.goods,Goods.Length);
        data.wageAdjustment = Mathf.Clamp(data.wageAdjustment, -2, 2);
        Array.Resize(ref data.laborPriorities, SectorNames.Length);
        for (int i = 0; i < data.laborPriorities.Length; i++)
            data.laborPriorities[i] = Mathf.Clamp(data.laborPriorities[i], 0, PriorityNames.Length - 1);
        LoadScenario(found);
        if(Adventure == null && !found && data.campaign && data.map>=0)ReadTutorialStart();
        state.sites.RemoveAll(site => {
            site.rule = rules[site.key];
            // Early starter saves listed the road at one junction twice.
            if (site.key == "road" && At(site.x,site.z)?.key == "road") return true;
            Mark(site,site);
            return false;
        });
        if(found && Adventure != null) FoundCampaign();
        else if(found&&state.map==-1)SeedPort();
        else if(found&&!RestoreTutorial()){
            for(int z=1;z<land.size-1;z++)for(int x=1;x<land.size-1;x++)if(land.oldRoad[land.Index(x,z)]) Add("road",x,z);
            var middle=new Vector2Int(114,114);
            var closest=state.sites.OrderBy(s=>Mathf.Abs(s.x-middle.x)+Mathf.Abs(s.z-middle.y)).FirstOrDefault();
            if(closest!=null){state.cx=closest.x;state.cz=closest.z;}
            else {var flat=Enumerable.Range(0,land.cells.Length).Where(i=>land.Buildable(i%land.size,i/land.size)).OrderBy(i=>Mathf.Abs(i%land.size-114)+Mathf.Abs(i/land.size-114)).First();state.cx=flat%land.size;state.cz=flat/land.size;}
        }
        RestoreHouseholds();
        Refresh(); if(found&&state.map==-1){for(int i=0;i<16;i++)Spawn();}
    }
    public Site At(int x,int z)=>x<0||z<0||x>=land.size||z>=land.size?null:grid[land.Index(x,z)];
    public Site Add(string key,int x,int z,bool rotated=false,int width=0,int depth=0) {
        var s=new Site{key=key,x=x,z=z,rotated=rotated,width=width,depth=depth,rule=rules[key],health=100};
        data.sites.Add(s);Mark(s,s);changed.Add(s);arrivalMapDirty=true;return s;
    }
    void Mark(Site s,Site value){for(int z=s.z;z<s.z+s.H;z++)for(int x=s.x;x<s.x+s.W;x++)grid[land.Index(x,z)]=value;}
    void SeedPort(){
        data.cx=35.2f;data.cz=39.8f;data.zoom=12.3f;data.year=700;data.coins=4250;
        for(int x=26;x<=53;x++){Add("road",x,37);Add("road",x,45);}
        for(int z=31;z<=51;z++)foreach(int x in new[]{29,38,47})if(At(x,z)==null)Add("road",x,z);
        for(int x=30;x<47;x++)if(At(x,31)==null)Add("road",x,31);
        Add("temple",31,38,false,6,5);Add("palace",39,39,false,5,5);Add("market",39,34).vendors=3;
        Add("granary",44,34);Add("well",36,35);Add("college",30,46);Add("podium",34,46);
        Add("maintenance",27,38);Add("trade",26,42);Add("store",44,46);Add("tax",39,46);
        Add("garden",36,43);Add("garden",35,43);Add("garden",44,40);Add("garden",45,40);
        foreach(var pair in new[]{new[]{30,32},new[]{32,32},new[]{34,32},new[]{36,32},new[]{30,35},new[]{32,35},new[]{34,35},new[]{36,46},new[]{36,49},new[]{39,32},new[]{41,32},new[]{43,32},new[]{45,32},new[]{48,38},new[]{48,40},new[]{48,43},new[]{27,46},new[]{27,49},new[]{41,46}}){
            var s=Add("house",pair[0],pair[1]);s.level=(s.x+s.z)%3;s.people=8+s.level*4;s.food=s.water=12;
        }
        Add("wheat",48,34);Add("wheat",51,34);Add("onion",48,46);Add("carrot",51,46);
        Add("grower",44,38);Add("olive",44,41);Add("olive",45,41);Add("olive",46,41);Add("olive",45,42);
        data.goods[0]=45;data.goods[1]=12;
    }
    public IEnumerable<Vector2Int> Perimeter(Site s) {
        for(int x=s.x;x<s.x+s.W;x++){yield return new Vector2Int(x,s.z-1);yield return new Vector2Int(x,s.z+s.H);}
        for(int z=s.z;z<s.z+s.H;z++){yield return new Vector2Int(s.x-1,z);yield return new Vector2Int(s.x+s.W,z);}
    }
    public Vector2Int Gate(Site s){foreach(var p in Perimeter(s))if(At(p.x,p.y)?.Road==true)return p;return new Vector2Int(-1,-1);}
    public void Refresh(){
        roads=0;reach=0;int net=0;foreach(var s in data.sites)s.net=-1;
        var q=new Queue<Site>();
        foreach(var s in data.sites){
            if(!s.Road)continue;roads++;
            if(s.net>=0)continue;s.net=net;q.Enqueue(s);
            while(q.Count>0){var a=q.Dequeue();foreach(var dir in Dirs){var b=At(a.x+dir.x,a.z+dir.y);if(b!=null&&b.Road&&b.net<0){b.net=net;q.Enqueue(b);}}}
            net++;
        }
        foreach(var s in data.sites.Where(s=>!s.Road)){var gate=Gate(s);s.net=At(gate.x,gate.y)?.net??-1;if(s.net>=0)reach++;}
        RefreshArrivalRoutes();
        Staff();
        RefreshStorage();
        foreach(var walker in walkers){
            var stop=walker.destination;
            if(stop==null)continue;
            if(At(stop.x,stop.z)==stop&&stop.net>=0&&stop.net==walker.source.net&&
               walker.route.All(p=>At(p.x,p.y)?.Road==true))continue;
            walker.destination=null;walker.route=null;
        }
    }
    static int VendorJobs(Site s)=>s.key=="market"?4*((s.vendors&1)+((s.vendors>>1)&1)+((s.vendors>>2)&1)):0;
    public int VendorCost=>data.difficulty=="Impossible"?30:data.difficulty=="Hard"?24:data.difficulty=="VeryEasy"?10:data.difficulty=="Easy"?16:20;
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
        var max = Vector2Int.Min(new Vector2Int(land.size - 1, land.size - 1), Vector2Int.Max(start, end));
        for (int z = min.y; z <= max.y; z++) {
            for (int x = min.x; x <= max.x; x++) {
                var site = At(x, z);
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
        sound?.Invoke("collapse");
        why = "";
        return true;
    }

    public bool CanPlace(string key,int x,int z,bool rot,out string why){
        var r=rules[key];why="";int w=rot?r.h:r.w,h=rot?r.w:r.h;
        if(x<0||z<0||x+w>land.size||z+h>land.size){why="Outside the city boundary";return false;}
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
        data.coins-=rules[key].cost;Refresh();sound?.Invoke("place_building");return true;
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
        if(Defeated)return;
        MonthSerial++;data.month++;if(data.month>=12){data.month=0;data.year--;data.priorProfit=data.annualProfit;data.annualProfit=0;Array.Copy(data.produced,data.lastProduced,Goods.Length);Array.Clear(data.produced,0,Goods.Length);}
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
                if(Has(s,"tax"))data.coins+=s.people*TaxRates[data.tax]*housing[s.level].tax/100;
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
            if(s.workers>0){
                float labor=(float)s.workers/Math.Max(1,JobsNeeded(s));
                s.progress+=labor;
                int good=-1,amount=0;
                switch(s.key){
                    case "wheat":if(data.month==6){good=0;amount=12;}break;
                    case "onion":if(data.month==3){good=14;amount=9;}break;
                    case "carrot":if(data.month==9){good=15;amount=9;}break;
                    case "fish":good=12;amount=2;break;
                    case "sheep":if(Nearby(s,"pasture",8)){good=1;amount=2;}break;
                    case "grower":if(Nearby(s,"grape",8)&&(!Nearby(s,"olive",8)||data.month%2==0)){good=8;amount=2;}else if(Nearby(s,"olive",8)){good=2;amount=2;}break;
                    case "wine":if(AvailableLoads(8,s.net)>0){good=9;amount=1;}break;
                    case "sculpture":if(AvailableLoads(6,s.net)>0){good=10;amount=1;}break;
                    case "ranch":if(FoodIds.Any(i=>AvailableLoads(i,s.net)>0)){good=11;amount=1;}break;
                    case "dairy":if(Nearby(s,"goat",8)){good=13;amount=2;}break;
                    case "hunt":if(NearLand(s,Land.Wood)){good=16;amount=2;}break;
                    case "urchin":good=17;amount=2;break;
                    case "mint":if(NearLand(s,Land.Rock))data.coins+=Mathf.RoundToInt(50*labor);break;
                    case "press":if(AvailableLoads(2,s.net)>0){good=3;amount=1;}break;
                    case "timber":if(NearLand(s,Land.Wood)){good=4;amount=2;}break;
                    case "quarry":if(NearLand(s,Land.Rock)||NearLand(s,Land.Cliff)){good=5;amount=2;}break;
                    case "bronze":if(NearLand(s,Land.Rock)){good=6;amount=1;}break;
                    case "armor":if(AvailableLoads(6,s.net)>0){good=7;amount=1;}break;
                }
                if(good>=0&&s.progress>=1){
                    int added=Deliver(good,amount,s.net, Adventure == null ? (Action<Site,int>)null :
                        (shelf,loads) => RecordTransfer(s, shelf, good, loads, s.rule.label, true));
                    if(added>0){
                        data.produced[good]+=added;
                        if(Adventure?.id=="broken-route" && data.episode==1 && good==7) ProgressRecord.armorMade+=added;
                        if(good==3)Withdraw(2,1,s.net);
                        if(good==7||good==10)Withdraw(6,1,s.net);
                        if(good==9)Withdraw(8,1,s.net);
                        if(good==11)WithdrawFood(1,s.net);
                        s.progress=0;
                    }
                }
            }
            s.risk+=s.rule.fire;s.wear+=s.rule.damage;
            if(s.risk>500||s.wear>500){News=s.rule.label+" was lost to "+(s.risk>500?"fire.":"collapse.");RemoveSite(s);sound?.Invoke("collapse");}
        }
        Refresh();data.coins-=MonthlyPayroll;if(data.aid>0)data.aid--;
        if(data.campaign)AdvanceCalendar();
        MonthOfFaith();
        if(!data.campaign&&data.military&&++data.raidTimer>=24){data.raidTimer=0;data.raiders=3+data.stage;data.enemyHp=data.raiders*figures["Non Player Greek Hoplite"].hp;data.invaderPlaced=false;News="An army approaches. Muster the city's defenders.";}
        if(!data.campaign&&!data.freePlay&&!data.won&&GoalMet()){data.stage++;sound?.Invoke("mission_victory");News="The council has marked a milestone in the city ledger.";if(data.stage>=3)data.won=true;}
    }
    bool NearLand(Site s,Land t){for(int x=s.x-5;x<=s.x+s.W+5;x++)for(int z=s.z-5;z<=s.z+s.H+5;z++)if(land.Get(x,z)==t)return true;return false;}
    bool Needs(int value)=>value>0;
    public string GoalDescription(EpisodeGoal goal, Scenario preview) {
        if(goal.type==7 && goal.a>=0 && goal.a<preview.neighbors.Length)return "Rule "+preview.neighbors[goal.a].name;
        return Describe(goal);
    }
    public int GoalTarget=>data.campaign?CurrentTarget:data.stage==0?320:data.stage==1?32:6000;
    public int GoalValue=>data.campaign?CurrentValue:data.stage==0?Population:data.stage==1?Food:data.coins;
    public string GoalName=>data.campaign?CurrentGoal:data.freePlay?"Open play":data.won?"City established":data.stage==0?"Welcome 320 residents":data.stage==1?"Store 32 loads of food":"Save 6,000 drachmas";
    bool GoalMet()=>GoalValue>=GoalTarget;
    public bool Trade(int good,bool buy){
        var networks=data.sites.Where(s=>s.key=="trade"&&s.net>=0&&s.workers>0).Select(s=>s.net).Distinct().ToArray();
        if(networks.Length==0){News="Build and staff a connected trading post.";return false;}
        int price=buy?BuyPrice(good):Price(good);
        if(data.campaign&&!CanTrade(good,buy)){News="Open a route to a city trading this good.";return false;}
        if(buy&&data.coins<price){News="Insufficient drachmas.";return false;}
        if(!networks.Any(net=>(buy?Deliver(good,1,net):Withdraw(good,1,net))==1)){
            News=buy?"No staffed storage on the trade route can accept this load.":"No stock on the trade route to export.";return false;
        }
        int payment=buy?-price:price;
        data.coins+=payment;data.tradeBalance+=payment;data.annualProfit+=payment;
        News=(buy?"Bought":"Sold")+" one load of "+Goods[good].ToLowerInvariant()+".";return true;}
    public void Walk(float dt){
        if(Defeated)return;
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
            var choices=Dirs.Select(d=>w.pos+d).Where(p=>At(p.x,p.y)?.Road==true&&At(p.x,p.y).key!="block").ToList();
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
        while(q.Count>0&&!prev.ContainsKey(b)){var cur=q.Dequeue();foreach(var d in Dirs){var p=cur+d;if(At(p.x,p.y)?.Road==true&&!prev.ContainsKey(p)){prev[p]=cur;q.Enqueue(p);}}}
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
}
