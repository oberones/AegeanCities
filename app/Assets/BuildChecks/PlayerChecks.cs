#if AEGEAN_BUILD_CHECK
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public partial class AegeanGame {
    string screenshot, testPath;
    int hudFrames;

    partial void StartVerification() {
        string[] args = Environment.GetCommandLineArgs();
        string Option(string key) {
            int i = Array.IndexOf(args, key);
            return i >= 0 && i + 1 < args.Length ? args[i + 1] : null;
        }
        replayAction=Option("--campaign-replay");
        screenshot = Option("--screenshot");
        testPath = Option("--self-test");
        if (automated) savePath = Path.Combine(Path.GetTempPath(), "AegeanCheck-" + Guid.NewGuid().ToString("N"), "city-v1.json");
        if (replayAction!=null){savePath=Option("--campaign-slot");StartCoroutine(ReplaySave());}
        if (screenshot != null) StartCoroutine(Capture());
        if (testPath != null) StartCoroutine(Test());
    }
    static void Write(string path,byte[] bytes){path=Path.GetFullPath(path);Directory.CreateDirectory(Path.GetDirectoryName(path));File.WriteAllBytes(path,bytes);}
    IEnumerator Capture(){for(int i=0;i<120;i++)yield return null;yield return new WaitForEndOfFrame();var tex=ScreenCapture.CaptureScreenshotAsTexture();Write(screenshot,tex.EncodeToPNG());Destroy(tex);QuitGame();}
    [Serializable] public class TestStep { public string step,detail;public bool passed;public TestStep(string s,bool b,string d){step=s;passed=b;detail=d;} }
    [Serializable] public class Measurement { public string group,name,unit; public int observed; }
    [Serializable] public class Report {
        public int version=1;
        public List<TestStep> steps=new List<TestStep>();
        public List<Measurement> measurements=new List<Measurement>();
        public MechanicsComparison mechanicsComparison = new MechanicsComparison();
        public void Measure(string group, string name, int observed, string unit) {
            measurements.Add(new Measurement { group=group, name=name, observed=observed, unit=unit });
        }
    }
    Color ReadTilePixel(Vector2Int p){
        var screen=cam.WorldToScreenPoint(new Vector3(p.x,sim.land.Y(p.x,p.y)+.14f,p.y));
        var pixel=new Texture2D(1,1,TextureFormat.RGB24,false);
        pixel.ReadPixels(new Rect((int)screen.x,(int)screen.y,1,1),0,0,false);
        var color=pixel.GetPixel(0,0);Destroy(pixel);return color;
    }
    IEnumerator TestRoadPreview(Report report){
        var start=new Vector2Int(53,45);
        var at=new Vector2((screenW-rail)/2,screenH/2);
        var first=start+Vector2Int.right;
        var second=first+Vector2Int.right;
        var end=second+Vector2Int.down;
        var previousCenter=view.center;
        int money=sim.data.coins,siteCount=sim.data.sites.Count;
        int allowance=2*sim.rules["road"].cost;
        sim.data.coins=allowance;
        Choose("road");view.center=start;view.CameraMove(rail*scale);
        var frame=new WaitForEndOfFrame();
        yield return frame;
        var bareFirst=ReadTilePixel(first);var bareEnd=ReadTilePixel(end);
        yield return null;
        cell=start;HandleMapGesture(at,true,true,false);
        cell=end;HandleMapGesture(at,false,true,false);
        yield return frame;
        var valid=ReadTilePixel(first);var overBudget=ReadTilePixel(end);
        bool visible=valid.g-valid.r>bareFirst.g-bareFirst.r+.06f&&overBudget.r-overBudget.g>bareEnd.r-bareEnd.g+.06f;
        yield return null;
        cell=first;HandleMapGesture(at,false,true,false);
        yield return frame;
        bool shortened=ReadTilePixel(end)==bareEnd;
        yield return null;
        HandleRightMouse(at,true,false,.01f);
        HandleMapGesture(at,false,false,true,true);
        HandleRightMouse(at,false,true,.01f);
        yield return frame;
        bool cancelled=ReadTilePixel(first)==bareFirst&&sim.data.sites.Count==siteCount&&sim.data.coins==allowance;
        yield return null;
        Choose("road");cell=start;HandleMapGesture(at,true,true,false);
        cell=end;HandleMapGesture(at,false,false,true);
        bool built=sim.At(first.x,first.y)?.key=="road"&&sim.At(second.x,second.y)?.key=="road"&&
            sim.At(end.x,end.y)==null&&sim.data.sites.Count==siteCount+2&&sim.data.coins==0;
        report.steps.Add(new TestStep("road drag preview",visible&&shortened&&cancelled&&built,
            $"Rendered affordable and over-budget paving: {visible}. Shortened path: {shortened}. Cancelled without building or spending: {cancelled}. Released onto the two previewed tiles: {built}."));
        sim.data.coins=money-allowance;view.center=previousCenter;
    }
    void TestClearLand(Report report) {
        StartCity(new CitySave(), true);
        // Four neighboring occupied homes in the starter port.
        var first = sim.At(30,32);
        var second = sim.At(32,32);
        var third = sim.At(34,32);
        var neighbor = sim.At(36,32);
        int money = sim.data.coins, people = sim.Population, price = sim.rules["clear"].cost;
        view.center = new Vector2(33,32);
        view.CameraMove(rail*scale);
        void Gesture(int x, int z, bool press, bool release) {
            var screen = cam.WorldToScreenPoint(new Vector3(x, sim.land.Y(x,z), z));
            cell = view.Pick(screen);
            var at = new Vector2(screen.x/scale, (Screen.height-screen.y)/scale);
            HandleMapGesture(at, press, !release, release);
        }
        Inspect(new Vector2Int(first.x,first.z));
        category = 3;
        Choose("clear");
        bool selectedTool = tool=="clear" && category==3 && page=="";
        Gesture(31,33,true,false);
        bool preview = clearHint!=null && clearHint.Contains(first.rule.label.ToLowerInvariant()) && sim.At(30,32)==first;
        Gesture(31,33,false,true);
        bool single = sim.At(30,32)==null && sim.At(31,33)==null && sim.data.coins==money-price
            && sim.Population==people-first.people && sim.At(32,32)==second;
        Gesture(35,33,true,false);
        Gesture(31,32,false,false);
        bool counted = clearHint!=null && clearHint.Contains("2 sites") && sim.At(34,32)==third;
        var center = new Vector2((screenW-rail)/2,screenH/2);
        HandleRightMouse(center,true,false,.01f);
        HandleRightMouse(center,false,true,.01f);
        Gesture(31,32,false,true);
        bool cancelled = tool=="" && sim.At(32,32)==second && sim.At(34,32)==third && sim.data.coins==money-price;

        Choose("clear");
        sim.data.coins = price;
        Gesture(35,33,true,false);
        Gesture(31,32,false,true);
        bool shortFunds = sim.At(32,32)==second && sim.At(34,32)==third && sim.data.coins==price;
        sim.data.coins = money-price;
        Gesture(35,33,true,false);
        Gesture(31,32,false,true);
        int finalMoney = money-3*price;
        bool area = sim.data.coins==finalMoney && sim.At(32,32)==null && sim.At(35,33)==null
            && sim.At(36,32)==neighbor && sim.Population==people-first.people-second.people-third.people;
        Gesture(32,32,true,false);
        Gesture(32,32,false,true);
        var loaded = new CitySimulation(JsonUtility.FromJson<CitySave>(JsonUtility.ToJson(sim.data)),false);
        bool persisted = loaded.data.coins==finalMoney && loaded.At(36,32)?.key=="house"
            && loaded.At(32,32)==null && loaded.At(35,33)==null && loaded.Place("house",30,32,false,out _);
        report.steps.Add(new TestStep("clear land",selectedTool && preview && single && counted && cancelled && shortFunds && area && persisted,
            $"Selected from inspection: {selectedTool}. Highlighted house: {preview}. Cleared its whole footprint: {single}. Counted two homes once each: {counted}. Cancelled: {cancelled}. Rejected unaffordable area: {shortFunds}. Cleared two homes and preserved their neighbor: {area}. Saved costs and rebuilt on cleared land: {persisted}."));

        var olderSave = loaded.data;
        olderSave.sites.Add(new Site {key="road", x=38, z=31});
        var olderCity = new CitySimulation(olderSave,false);
        bool junction = olderCity.Place("clear",38,31,false,out _) && olderCity.At(37,31)?.Road==true;
        int wood = Array.IndexOf(olderCity.land.cells,Land.Wood);
        bool forest = wood>=0 && olderCity.Place("clear",wood%olderCity.land.size,wood/olderCity.land.size,false,out _);
        var reopened = new CitySimulation(JsonUtility.FromJson<CitySave>(JsonUtility.ToJson(olderCity.data)),false);
        report.steps.Add(new TestStep("cleared roads and trees",junction && forest && reopened.At(38,31)==null && reopened.land.cells[wood]==Land.Grass,
            "Cleared a duplicated junction from an older save and a woodland tile, then checked both after reopening the city."));
    }
    void TestWorkforce(Report report){
        var city = new CitySimulation(new CitySave(),true);
        report.Measure("economy", "Starter port treasury", city.data.coins, "drachmas");
        report.Measure("time", "Starting year in starter port", city.data.year, "BC");
        const CitySimulation.Sector farming = CitySimulation.Sector.Husbandry;
        int originalFarmers = city.sectorWorkers[(int)farming];
        int originalEmployed = city.Employed;
        city.SetLaborPriority(farming,5);
        int farmers = city.sectorWorkers[(int)farming];
        bool reassigned = farmers > originalFarmers && city.Employed == originalEmployed
            && city.sectorWorkers.Sum() == city.Employed;
        city.SetLaborPriority(farming,0);
        report.steps.Add(new TestStep("labor priority",reassigned && city.sectorWorkers[(int)farming] == originalFarmers,
            "During a shortage, husbandry went from "+originalFarmers+" workers to "+farmers+" when prioritized and returned to its previous staffing when reset."));

        city.SetWages(-2);
        int lowWorkforce = city.Workforce, lowCost = city.MonthlyPayroll;
        city.SetWages(2);
        int highWorkforce = city.Workforce, highCost = city.MonthlyPayroll;
        city.data.tax = 0;
        int treasury = city.data.coins;
        city.TickMonth();
        int paid = treasury-city.data.coins;
        report.steps.Add(new TestStep("wages and payroll",highWorkforce>lowWorkforce && highCost>lowCost && paid==city.MonthlyPayroll,
            "Raising wages increased available workers from "+lowWorkforce+" to "+highWorkforce+". The treasury paid "+paid+" drachmas for the following month."));

        Site wharf = null;
        for(int z=1; z<city.land.size-3 && wharf==null; z++){
            for(int x=1; x<city.land.size-3 && wharf==null; x++)
                if(city.Place("wharf",x,z,false,out _))wharf=city.At(x,z);
        }
        if(wharf==null){
            report.steps.Add(new TestStep("trireme crews",false,"Could not place a coastal wharf."));
            return;
        }
        if(wharf.net<0){
            foreach(var tile in city.Perimeter(wharf))
                if(city.Place("road",tile.x,tile.y,false,out _))break;
        }
        city.SetLaborPriority(CitySimulation.Sector.Military,5);
        var navalGoal=new EpisodeGoal{type=3,a=57,b=1};
        bool manned=wharf.workers==100 && city.Progress(navalGoal,0)==1;
        int jobs=city.Jobs, otherWorkers=city.Employed-wharf.workers;
        city.SetWharfCrew(wharf,false);
        report.Measure("workforce", "Crew release", jobs-city.Jobs, "jobs per trireme wharf");
        bool released=wharf.workers==0 && city.Jobs==jobs-100 && city.Employed>otherWorkers && city.Progress(navalGoal,0)==0;
        var restored=new CitySimulation(JsonUtility.FromJson<CitySave>(JsonUtility.ToJson(city.data)),false);
        var restoredWharf=restored.At(wharf.x,wharf.z);
        bool kept=restoredWharf.crewOffDuty && restoredWharf.workers==0 && restored.data.wageAdjustment==2
            && restored.data.laborPriorities[(int)CitySimulation.Sector.Military]==5;
        restored.SetWharfCrew(restoredWharf,true);
        report.steps.Add(new TestStep("trireme crews",manned && released && kept && restoredWharf.workers==100 && restored.Progress(navalGoal,0)==1,
            "The coastal wharf released its 100 jobs, preserved its off-duty setting across a save, and counted toward the naval objective again after recall."));
    }
    IEnumerator Test(){
        var r=new Report();for(int i=0;i<10;i++)yield return null;
        bool freshTitle=atTitle&&page=="welcome"&&!hasSave;
        OpenTutorials("welcome");
        ClosePanel();
        freshTitle &= atTitle&&page=="welcome";
        EnterPort();
        r.steps.Add(new TestStep("start screen",freshTitle&&!atTitle&&page==""&&sim.data.month==0,
            "The city waited on the start screen, the tutorial list returned there, and Enter Kallipolis opened the port."));
        int initialFrame=Time.frameCount;float initialTime=Time.realtimeSinceStartup;
        var start=view.center;int count=sim.walkers.Count;var walker=sim.walkers.FirstOrDefault();var from=walker?.pos??default;
        for(float time=0;time<2.2f;time+=Time.unscaledDeltaTime){if(time<.65f)Pan(1,0,Time.unscaledDeltaTime);yield return null;}
        float distance=(view.center-start).magnitude;bool walked=walker!=null&&(walker.pos!=from||walker.steps>1);
        r.steps.Add(new TestStep("move",distance>1&&walked,"Camera moved "+distance.ToString("F1")+" tiles; "+count+" walkers were present and a resident traversed a road."));
        Vector2 anchor=new Vector2((screenW-rail)/2,screenH/2);
        Vector2 panStart=view.center;
        HandleRightMouse(anchor,true,false,.05f);
        bool matchedArrows=true;
        foreach(var direction in new[]{Vector2.right,Vector2.up,Vector2.left,Vector2.down}){
            var before=view.center;
            Pan(direction.x,direction.y,.05f);
            var keyStep=view.center-before;
            view.center=before;
            var heldAt=anchor+new Vector2(direction.x,-direction.y)*20;
            for(int frame=1;frame<=2;frame++){
                HandleRightMouse(heldAt,false,false,.05f);
                matchedArrows&=Vector2.Distance(view.center,before+frame*keyStep)<.001f;
            }
        }
        var beforeRelease=view.center;
        HandleRightMouse(anchor,false,true,.05f);
        bool stopped=!HandleRightMouse(anchor+Vector2.right*20,false,false,.05f)&&view.center==beforeRelease;
        bool keptTool=tool=="road";
        HandleRightMouse(anchor,true,false,.05f);
        HandleRightMouse(anchor+Vector2.right,false,true,.05f);
        r.steps.Add(new TestStep("right mouse pan",matchedArrows&&stopped&&keptTool&&tool=="",
            "Compared held mouse panning with all four arrow directions, checked release stops movement and checked a click still cancels the road tool."));
        view.center=panStart;
        var palace=sim.data.sites.First(o=>o.key=="palace");
        var market=sim.data.sites.First(o=>o.key=="market");
        void ClickTile(int x,int z){
            var screen=cam.WorldToScreenPoint(new Vector3(x,sim.land.Y(x,z),z));
            cell=view.Pick(screen);
            var at=new Vector2(screen.x/scale,(Screen.height-screen.y)/scale);
            HandleMapGesture(at,true,true,false);
            HandleMapGesture(at,false,false,true);
        }
        view.center=new Vector2(palace.x,palace.z);view.CameraMove(rail*scale);
        ClickTile(palace.x,palace.z);
        bool opened=page=="inspect"&&selected==palace;
        ClickTile(market.x,market.z);
        bool switched=page=="inspect"&&selected==market;
        ClickTile(palace.x+1,palace.z+1);
        bool switchedBack=page=="inspect"&&selected==palace;
        r.steps.Add(new TestStep("building inspection",opened&&switched&&switchedBack,
            $"Opened the palace: {opened}. Switched to the agora: {switched}. Switched back without closing: {switchedBack}."));
        view.center=panStart;
        yield return TestRoadPreview(r);
        var road=new Vector2Int(54,37);var home=new Vector2Int(54,38);int money=sim.data.coins;Choose("road");Act(road);Choose("house");Act(home);
        var s=sim.At(home.x,home.y);bool acted=s!=null&&s.key=="house"&&s.net>=0&&sim.At(road.x,road.y)?.Road==true&&money-sim.data.coins==sim.rules["house"].cost+sim.rules["road"].cost;
        r.steps.Add(new TestStep("act",acted,"Placed a road and connected housing; treasury change "+(money-sim.data.coins)+" drachmas."));
        for (int step=0; s!=null && s.people==0 && step<12000; step++) AdvanceCityTime(1f/30);
        yield return null;
        r.steps.Add(new TestStep("households",s!=null&&s.people>0,"New housing welcomed "+(s?.people??0)+" residents."));
        if (s!=null) r.Measure("housing", "Base monthly immigration", s.people, "people/house");
        r.steps.Add(new TestStep("hud",hudFrames>=3,"Rendered treasury, residents, food, date and settlement objective in "+hudFrames+" frames."));
        float rendered=(Time.frameCount-initialFrame)/(Time.realtimeSinceStartup-initialTime);
        r.steps.Add(new TestStep("display",rendered>0,Screen.width+" × "+Screen.height+" at "+rendered.ToString("F1")+" frames per second on the starting settlement."));
        var saved=JsonUtility.FromJson<CitySave>(JsonUtility.ToJson(sim.data));
        var loaded=new CitySimulation(saved,false);
        r.steps.Add(new TestStep("restore",loaded.At(home.x,home.y)?.people==s?.people&&loaded.Population==sim.Population&&saved.coins==sim.data.coins,"Restored population, treasury and a newly placed dwelling from the save format."));
        var hall=sim.data.sites.First(o=>o.key=="palace");Inspect(new Vector2Int(hall.x,hall.z));sim.Muster();
        var unit=sim.data.companies.FirstOrDefault();if(unit!=null){var before=new Vector2(unit.x,unit.z);sim.Order(1,new Vector2Int(hall.x+2,hall.z-2));
            for(int n=0;n<45;n++){sim.StepCompanies(1f/30f);yield return null;}
            r.steps.Add(new TestStep("company",Vector2.Distance(before,new Vector2(unit.x,unit.z))>.3f,"A mustered company moved toward its standard."));}
        else r.steps.Add(new TestStep("company",false,"The palace could not muster a company."));
        TestBuildings(r);
        TestHarvestYear(r);
        var shrine=sim.data.sites.First(o=>o.key=="temple");sim.Withdraw(0,sim.data.goods[0]);sim.Pray(shrine);
        bool grain=sim.data.goods[0]==32;sim.Withdraw(0,sim.data.goods[0]);sim.Pray(shrine);
        r.steps.Add(new TestStep("sanctuary",grain&&sim.data.goods[0]==0&&sim.rules["temple"].w==12&&sim.rules["temple"].h==18,"Demeter supplied a granary, observed the prayer cooldown and used a 12 × 18 tile construction plan."));
        Open("workforce");yield return null;TestWorkforce(r);
        TestStorageOrders(r);
        yield return TestCharacterInspection(r);
        TestClearLand(r);
        yield return TestTradingPostModel(r);
        TestArrivalRoads(r);
        TestArrivalSides(r);
        yield return TestHousingModels(r);
        StartCity(new CitySave{map=0,campaign=true},true);yield return null;
        r.Measure("Zeus and Europa", "Starting treasury", sim.data.coins, "drachmas");
        r.Measure("Zeus and Europa", "Starting year", sim.data.year, "BC");
        r.Measure("Zeus and Europa", "Founding of Thebes goal 1", sim.GoalTarget, "goal units");
        bool opening=sim.data.coins==5000&&sim.data.year==1150&&sim.GoalTarget==1000&&sim.Episode.title=="Founding of Thebes"&&sim.Price(5)==84;
        r.steps.Add(new TestStep("adventure",opening,sim.Episode.title+" began in "+sim.data.year+" BC with "+sim.data.coins+" drachmas, a goal of "+sim.GoalTarget+" residents and marble priced at "+sim.Price(5)+"."));
        TestDiplomacy(r);
        yield return TestTutorialGuide(r);
        int tutorial=maps.First(m=>m.adventure=="housing").id;
        StartCity(new CitySave{map=tutorial,campaign=true},true);yield return null;
        r.steps.Add(new TestStep("tutorial",sim.data.campaign&&sim.Population==88&&sim.data.sites.Count(o=>o.key=="house")==11,"Restored "+sim.Population+" residents in "+sim.data.sites.Count(o=>o.key=="house")+" homes from the first tutorial save."));
        yield return TestTutorialViews(r);
        TestCharacterCast(r);
        TestCampaignFounding(r);
        TestOpeningTrade(r);
        TestBronzeRouteClosure(r);
        if(sim.Adventure?.id=="broken-route" && sim.data.episode==2){
            page="world";yield return CaptureCampaignFrame("argolid-replacement");
        }
        TestArmorDispatchAndEnding(r);
        TestCoastalFishService(r);
        TestCoastalStoresAndResettlement(r);
        TestProvisionsChoice(r);
        TestCoastalRaid(r);
        yield return TestFoundingInterface(r);
        TestLegacyCityAndRecovery(r);
        TestCampaignResume(r);
        TestCampaignParity(r);
        if(campaignSaves.ContainsKey("bargain-kept"))yield return TestCampaignFrameRates(r);
        if(lostDefenders!=null)yield return TestDefeatInterface(r);
        yield return TestCampaignViews(r);
        yield return TestProcessResume(r);
        TestSavedCityMenu(r);
        CompareMechanics(r);
        Write(testPath,System.Text.Encoding.UTF8.GetBytes(JsonUtility.ToJson(r,true)));QuitGame(r.steps.All(a=>a.passed)?0:1);
    }
    void TestSavedCityMenu(Report report) {
        try {
            int originalCoins=sim.data.coins;
            bool first=SaveGame()&&hasSave;
            sim.data.coins+=100;
            bool second=SaveGame();
            sim.data.coins+=100;
            RequestLoad();
            bool prompt=page=="load"&&sim.data.coins==originalCoins+200;
            bool latest=LoadGame()&&sim.data.coins==originalCoins+100;
            File.WriteAllText(savePath,"broken");
            bool recovered=LoadGame()&&sim.data.coins==originalCoins;
            bool preserved=SaveGame()&&File.Exists(savePath+".bak");
            File.WriteAllText(savePath,"broken");
            preserved &= LoadGame()&&sim.data.coins==originalCoins;
            File.WriteAllText(savePath+".bak","broken");
            var previous=sim;
            bool safe=!LoadGame()&&sim==previous&&sim.data.coins==originalCoins;
            report.steps.Add(new TestStep("saved city menu",first&&second&&prompt&&latest&&recovered&&preserved&&safe,
                $"Confirmed loading: {prompt}. Restored latest save: {latest}. Recovered earlier save: {recovered}. Preserved recovery copy: {preserved}. Kept the open city after a failed load: {safe}."));
            bool intercepted=!CanQuit()&&page=="quit";
            ClosePanel();
            bool cancelled=page=="menu"&&sim==previous;
            CanQuit();
            string realCheckPath=savePath;
            try {
                // Using a file as the parent directory forces the normal write to fail.
                savePath=Path.Combine(realCheckPath,"city.json");
                bool stayed=!SaveGame()&&!allowQuit&&page=="quit"&&fileMessage.Length>0;
                report.steps.Add(new TestStep("quit confirmation",intercepted&&cancelled&&stayed,
                    $"Offered to save before leaving: {intercepted}. Cancelled safely: {cancelled}. Stayed open after a failed save: {stayed}."));
            } finally {savePath=realCheckPath;}
            report.steps.Add(new TestStep("retry saving after a write failure",SaveGame() && LoadGame() &&
                sim.data.coins==originalCoins,"Restored the writable path and explicitly saved the open city."));
        } finally {
            string folder=Path.GetDirectoryName(savePath);
            if(Directory.Exists(folder))Directory.Delete(folder,true);
        }
    }
}
#endif
