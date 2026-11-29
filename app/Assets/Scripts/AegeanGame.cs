using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public partial class AegeanGame:MonoBehaviour {
    public CitySimulation sim;CityView view;Camera cam;AudioSource music,fx;
    string tool="road", page="", notice="", screenshot,testPath;int category, hudFrames, playlist,companyMask;
    bool paused, rotated, muted, drag, startNewConfirm, musicWasBattle;
    float noticeUntil,tick,walkDebt,anim,scale,screenW,screenH,rail,volume=.32f;
    Vector2 pointer,lastPointer; Vector2Int cell,dragStart;Site selected;
    const float RightPanThreshold=5f;
    Vector2 rightPressPosition;
    bool rightPressedOnMap, rightPanStarted;
    string difficulty="Normal";MapInfo[] maps;int newMap=-1;Vector2 mapScroll;
    int newMode,palettePage;string[] modeNames={"Adventure","Military open play","Sandbox"};
    static readonly string[] Months={"January","February","March","April","May","June","July","August","September","October","November","December"};
    static readonly string[] Tracks={"Amolfi","Perifanos","Proi","Eplitha","Eilavia","Mnimio","Oyonos","Zoi","Iremos","Afigisi","Naoss","Fengari"};
    string savePath=>Path.Combine(Application.persistentDataPath,"city-v1.json");
    bool automated=>screenshot!=null||testPath!=null;
    public static string Option(string key){var a=Environment.GetCommandLineArgs();int i=Array.IndexOf(a,key);return i>=0&&i+1<a.Length?a[i+1]:null;}
    void Awake(){
        screenshot=Option("--screenshot");testPath=Option("--self-test");Application.runInBackground=true;
        QualitySettings.vSyncCount=0;Application.targetFrameRate=120;
        cam=GetComponent<Camera>();if(cam==null)cam=gameObject.AddComponent<Camera>();if(GetComponent<AudioListener>()==null)gameObject.AddComponent<AudioListener>();
        music=gameObject.AddComponent<AudioSource>();fx=gameObject.AddComponent<AudioSource>();music.playOnAwake=fx.playOnAwake=false;
        SetupAudio();maps=JsonUtility.FromJson<MapList>(Resources.Load<TextAsset>("Maps/index").text).maps;
        Metrics();StartCity(new CitySave(),true);
        if(screenshot!=null)StartCoroutine(Capture());if(testPath!=null)StartCoroutine(Test());
    }
    void StartCity(CitySave state,bool found){
        if(view!=null)view.Dispose();narrator.Stop();sim=new CitySimulation(state,found);sim.sound=Play;view=new CityView(sim,cam,rail*scale);
        page="";selected=null;tool="road";category=0;companyMask=0;palettePage=0;tick=walkDebt=anim=0;rotated=paused=drag=false;rightPressedOnMap=false;startNewConfirm=false;
        if(found&&state.campaign&&sim.Episode!=null){Say(sim.Episode.title);page="adventure";Briefing();}else if(found&&state.map!=-1)Say("Lay roads and connect housing to welcome your first residents.");
    }
    void Metrics(){scale=Mathf.Clamp(Mathf.Min(Screen.width/1230f,Screen.height/785f),.55f,2.6f);screenW=Screen.width/scale;screenH=Screen.height/scale;rail=Mathf.Clamp(screenW*.205f,260,305);}
    void Update(){
        Metrics();float dt=Mathf.Min(.1f,Time.unscaledDeltaTime);
        if(!automated||testPath!=null)HandleInput(dt);
        if(!paused&&page==""||!paused&&page=="inspect"){
            float scaled=dt*sim.data.speed*.01f;anim+=scaled;tick+=scaled;walkDebt+=scaled;
            while(walkDebt>=1f/30){sim.Walk(1f/30);walkDebt-=1f/30;}
            if(tick>=8){tick-=8;sim.TickMonth();if(sim.changed.Count>0)view.SyncSites();}
        }
        view.CameraMove(rail*scale);view.MovePeople(anim);view.DrawCompanies(anim);
        if(!automated&&!muted){
            bool battle=sim.data.raiders>0;
            if(!music.isPlaying||battle!=musicWasBattle){musicWasBattle=battle;music.clip=Resources.Load<AudioClip>("Music/"+(battle?BattleTracks[battleTrack++%BattleTracks.Length]:Tracks[playlist++%Tracks.Length]));music.volume=volume;music.Play();}
        }
        MixSound();
    }
    bool OnMap(Vector2 p)=>p.x>=0&&p.x<screenW-rail&&p.y>52&&p.y<screenH-32;
    void HandleInput(float dt){
        pointer=new Vector2(Input.mousePosition.x/scale,(Screen.height-Input.mousePosition.y)/scale);cell=view.Pick(Input.mousePosition);
        if(Input.GetKeyDown(KeyCode.Escape)){if(page!="")page="";else if(tool!=""){tool="";selected=null;}else page="menu";drag=rightPressedOnMap=false;}
        if(page!=""&&page!="inspect"){drag=rightPressedOnMap=false;view.Highlight(0,0,1,1,true,false);return;}
        for(int i=0;i<5;i++){if(!Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha1+i)))continue;
            if(Input.GetKey(KeyCode.LeftControl)||Input.GetKey(KeyCode.RightControl))sim.data.bindings[i]=companyMask;
            if(Input.GetKey(KeyCode.LeftAlt)||Input.GetKey(KeyCode.RightAlt)){companyMask=sim.data.bindings[i];tool="";Say("Company group "+(i+1)+" selected.");}}
        if(Input.GetKeyDown(KeyCode.Space)||Input.GetKeyDown(KeyCode.P))paused=!paused;
        if(Input.GetKeyDown(KeyCode.LeftBracket))ChangeSpeed(-10);
        if(Input.GetKeyDown(KeyCode.RightBracket))ChangeSpeed(10);
        if(Input.GetKeyDown(KeyCode.R)){if(tool=="")Choose("road");else rotated=!rotated;}
        if(Input.GetKeyDown(KeyCode.H))Choose("house");
        if(Input.GetKeyDown(KeyCode.F5))SaveGame();if(Input.GetKeyDown(KeyCode.F9))LoadGame();
        float h=(Input.GetKey(KeyCode.RightArrow)||Input.GetKey(KeyCode.D)?1:0)-(Input.GetKey(KeyCode.LeftArrow)||Input.GetKey(KeyCode.A)?1:0);
        float v=(Input.GetKey(KeyCode.UpArrow)||Input.GetKey(KeyCode.W)?1:0)-(Input.GetKey(KeyCode.DownArrow)||Input.GetKey(KeyCode.S)?1:0);
        bool usingRightMouse=HandleRightMouse(pointer,Input.GetMouseButtonDown(1),Input.GetMouseButtonUp(1),dt);
        if(Application.isFocused&&pointer.x>0&&pointer.y>0&&!automated&&page==""&&!drag&&!usingRightMouse){
            if(pointer.x<4)h--;if(pointer.x>screenW-4)h++;if(pointer.y<3)v++;if(pointer.y>screenH-3)v--;
        }
        if(!usingRightMouse&&Input.GetMouseButton(2)&&OnMap(pointer)){var delta=pointer-lastPointer;h=-delta.x*.12f/Mathf.Max(dt,.005f);v=delta.y*.12f/Mathf.Max(dt,.005f);}
        lastPointer=pointer;Pan(h,v,dt);
        float wheel=Input.mouseScrollDelta.y;
        if(wheel!=0&&OnMap(pointer))view.zoom=Mathf.Clamp(view.zoom-wheel*.75f,5,28);
        else if(wheel!=0&&pointer.x>=screenW-rail&&page==""){category=(category+(wheel<0?1:4))%5;tool="";}
        HandleMapGesture(pointer,Input.GetMouseButtonDown(0),Input.GetMouseButton(0),Input.GetMouseButtonUp(0),usingRightMouse);
    }
    void HandleMapGesture(Vector2 at,bool pressed,bool held,bool released,bool usingRightMouse=false){
        bool on=OnMap(at)&&!MapOverlayHit(at)&&!usingRightMouse;
        if(pressed&&on){dragStart=cell;drag=true;}
        var rule=tool!=""?sim.rules[tool]:null;
        bool preview=drag&&held&&!released&&on&&(tool=="road"||tool=="avenue");
        bool okay=rule!=null&&sim.CanPlace(tool,cell.x,cell.y,rotated,out _);
        view.Highlight(cell.x,cell.y,rotated?rule?.h??1:rule?.w??1,rotated?rule?.w??1:rule?.h??1,okay,on&&rule!=null&&!preview);
        if(preview)view.PreviewRoad(tool,PlacementPath(dragStart,cell),rotated);
        if(released&&drag){
            drag=false;if(!on)return;
            if(page=="inspect"){Inspect(cell);return;}
            if(rule==null){
                var company=sim.data.companies.FirstOrDefault(c=>Mathf.Abs(c.x-cell.x)<1.25f&&Mathf.Abs(c.z-cell.y)<1.25f);
                if(company!=null&&company.id<30){int bit=1<<company.id;companyMask=Input.GetKey(KeyCode.LeftShift)?companyMask^bit:bit;Say("Company "+(company.id+1)+" selected. Click ground to move.");}
                else if(companyMask!=0){sim.Order(companyMask,cell);Say(sim.News);}else Inspect(cell);return;}
            if(dragStart!=cell&&(tool=="road"||tool=="wall"||tool=="avenue")){
                int n=0;string why="";
                foreach(var p in PlacementPath(dragStart,cell))if(sim.Place(tool,p.x,p.y,rotated,out why))n++;
                if(n>0){view.SyncSites();Say(n+" tiles placed.");}else Say(why);
            }else Act(cell);
        }
    }
    static IEnumerable<Vector2Int> PlacementPath(Vector2Int start,Vector2Int end){
        var p=start;
        for(int i=0;i<256;i++){
            yield return p;
            if(p==end)yield break;
            if(Mathf.Abs(end.x-p.x)>=Mathf.Abs(end.y-p.y))p.x+=Math.Sign(end.x-p.x);
            else p.y+=Math.Sign(end.y-p.y);
        }
    }
    bool MapOverlayHit(Vector2 p)=>p.x<289&&p.y>screenH-120||p.x<280&&p.y<155;
    void OnApplicationFocus(bool focused){if(!focused)drag=rightPressedOnMap=false;}
    bool HandleRightMouse(Vector2 at,bool pressed,bool released,float dt){
        if(pressed){
            rightPressedOnMap=OnMap(at)&&!MapOverlayHit(at);
            rightPressPosition=at;
            rightPanStarted=false;
            if(rightPressedOnMap)drag=false;
        }
        if(!rightPressedOnMap)return false;

        Vector2 offset=at-rightPressPosition;
        float distance=Mathf.Max(Mathf.Abs(offset.x),Mathf.Abs(offset.y));
        if(distance>=RightPanThreshold){
            rightPanStarted=true;
            if(!released)Pan(offset.x/distance,-offset.y/distance,dt);
        }
        if(released){
            rightPressedOnMap=false;
            if(!rightPanStarted&&OnMap(at)&&!MapOverlayHit(at)){
                if(tool!=""||companyMask!=0){tool="";companyMask=0;selected=null;page="";}
                else Inspect(cell);
            }
        }
        return true;
    }
    void Pan(float h,float v,float dt){var east=cam.transform.right;var north=new Vector3(-east.z,0,east.x);var d=(east*h+north*v)*view.zoom*dt*1.2f;view.center+=new Vector2(d.x,d.z);}
    void Act(Vector2Int p){if(tool=="")return;if(sim.Place(tool,p.x,p.y,rotated,out var why)){view.SyncSites();if(tool=="clear")view.Invalidate(p.x,p.y);Say(sim.rules[tool].label+"  ·  "+sim.rules[tool].cost+" dr");}else Say(why);}
    void Choose(string key){drag=false;companyMask=0;tool=key;selected=null;page="";category=sim.rules[key].group;rotated=false;Play("button");}
    void Inspect(Vector2Int p){
        var site=sim.At(p.x,p.y);
        var w=sim.walkers.FirstOrDefault(a=>a.pos==p);
        if(w!=null&&(site==null||site.Road)){Say("Citizen from "+w.source.rule.label.ToLowerInvariant());Play(w.role=="well"?"wtb_i_1":w.role=="college"?"art_i_1":"pdl_i_1");return;}
        if(site!=null){selected=site;page="inspect";tool="";SoundAt(p,true);return;}
        Say(sim.land.Get(p.x,p.y).ToString()+"  ·  "+p.x+", "+p.y);
    }
    void ChangeSpeed(int delta){sim.data.speed=Mathf.Clamp(sim.data.speed+delta,10,100);Say("Game speed "+sim.data.speed+"%");}
    void Say(string s){notice=s;noticeUntil=Time.realtimeSinceStartup+3.6f;}
    void Play(string name){if(automated||muted)return;var clip=Resources.Load<AudioClip>("Sound/"+name);if(clip!=null)fx.PlayOneShot(clip,.38f);}
    void SaveGame(){try{var s=sim.data;s.cx=view.center.x;s.cz=view.center.y;s.zoom=view.zoom;Directory.CreateDirectory(Path.GetDirectoryName(savePath));string temp=savePath+".tmp";File.WriteAllText(temp,JsonUtility.ToJson(s));if(File.Exists(savePath))File.Replace(temp,savePath,savePath+".bak");else File.Move(temp,savePath);Say("City saved.");page="";}catch(Exception e){Say("Save failed. "+e.Message);}}
    void LoadGame(){try{var state=JsonUtility.FromJson<CitySave>(File.ReadAllText(savePath));if(state==null||state.version!=1||state.sites==null)throw new IOException("Unreadable city.");StartCity(state,false);Say("City restored.");}catch(Exception e){Say("Could not load city. "+e.Message);}}
    string PlaceName=>sim.Scenario==null?"Kallipolis":sim.Scenario.neighbors.Where(n=>n.kind==(maps[sim.data.map].colony>0?1:0)).Skip(Mathf.Max(0,maps[sim.data.map].colony-1)).FirstOrDefault()?.name??maps[sim.data.map].adventure;
    void FinishEpisode(){
        if(!sim.EpisodeReady)return;
        var old=sim.data;var voice=sim.Episode.voice;bool colonyNext=sim.Episode.nextColony;bool colony=sim.Scenario.parent!=sim.Scenario.map;
        sim.EndEpisode();
        if(colony&&!string.IsNullOrEmpty(old.motherSave)){
            var mother=JsonUtility.FromJson<CitySave>(old.motherSave);mother.coins=old.coins;mother.year=old.year;mother.month=old.month;mother.favorChange=old.favorChange;
            for(int i=0;i<mother.goods.Length;i++)mother.goods[i]+=old.goods[i];StartCity(mother,false);page="adventure";Briefing();return;}
        var next=CitySimulation.scenarios.Where(s=>s.parent==old.map&&s.map!=old.map).Skip(old.lastColony).FirstOrDefault();
        if(colonyNext&&next!=null){
            old.lastColony++;var child=new CitySave{map=next.map,difficulty=old.difficulty,campaign=true,motherSave=JsonUtility.ToJson(old),favorChange=old.favorChange};
            StartCity(child,true);child.coins=old.coins;child.year=old.year;child.month=old.month;page="adventure";
        }else {
            page="adventure";
            if(old.won&&!string.IsNullOrEmpty(voice))Narrate(voice.Split('_')[0]+"_v");
            else Briefing();
        }
    }
    static void Write(string path,byte[] bytes){path=Path.GetFullPath(path);Directory.CreateDirectory(Path.GetDirectoryName(path));File.WriteAllBytes(path,bytes);}
    IEnumerator Capture(){for(int i=0;i<120;i++)yield return null;yield return new WaitForEndOfFrame();var tex=ScreenCapture.CaptureScreenshotAsTexture();Write(screenshot,tex.EncodeToPNG());Destroy(tex);Application.Quit();}
    [Serializable] public class TestStep { public string step,detail;public bool passed;public TestStep(string s,bool b,string d){step=s;passed=b;detail=d;} }
    [Serializable] public class Measurement { public string group,name,unit; public int observed; }
    [Serializable] public class Report {
        public int version=1;
        public List<TestStep> steps=new List<TestStep>();
        public List<Measurement> measurements=new List<Measurement>();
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
    void TestWorkforce(Report report){
        var city = new CitySimulation(new CitySave(),true);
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
        float until=Time.realtimeSinceStartup+10;while(s!=null&&s.people==0&&Time.realtimeSinceStartup<until)yield return null;
        r.steps.Add(new TestStep("households",s!=null&&s.people>0,"New housing welcomed "+(s?.people??0)+" residents."));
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
        string[] settings={"VeryEasy","Easy","Normal","Hard","Impossible"};
        int[] roadCost={2,2,3,4,5},fountainCost={16,30,35,42,50},houseCost={10,15,20,25,30};
        for(int d=0;d<settings.Length;d++){
            var city=new CitySimulation(new CitySave{difficulty=settings[d]},true);
            bool Measure(string key,int x,int z,int expected){
                int before=city.data.coins;
                if(!city.Place(key,x,z,false,out _))return false;
                int spent=before-city.data.coins;
                r.measurements.Add(new Measurement{group=settings[d]+" buildings",name=city.rules[key].label+" cost",unit="drachmas",observed=spent});
                return spent==expected;
            }
            bool a=Measure("road",54,37,roadCost[d]);
            bool b=Measure("well",54,38,fountainCost[d]);
            bool c=Measure("house",54,35,houseCost[d]);
            r.steps.Add(new TestStep("construction "+settings[d],a&&b&&c,settings[d]+" road, fountain and dwelling treasury charges compared with the original building table."));
        }
        var shrine=sim.data.sites.First(o=>o.key=="temple");sim.Withdraw(0,sim.data.goods[0]);sim.Pray(shrine);
        bool grain=sim.data.goods[0]==32;sim.Withdraw(0,sim.data.goods[0]);sim.Pray(shrine);
        r.steps.Add(new TestStep("sanctuary",grain&&sim.data.goods[0]==0&&sim.rules["temple"].w==12&&sim.rules["temple"].h==18,"Demeter supplied a granary, observed the prayer cooldown and used a 12 × 18 tile construction plan."));
        Open("workforce");yield return null;TestWorkforce(r);
        TestStorageOrders(r);
        StartCity(new CitySave{map=0,campaign=true},true);yield return null;
        bool opening=sim.data.coins==5000&&sim.data.year==1150&&sim.GoalTarget==1000&&sim.Episode.title=="Founding of Thebes"&&sim.Price(5)==84;
        r.steps.Add(new TestStep("adventure",opening,sim.Episode.title+" began in "+sim.data.year+" BC with "+sim.data.coins+" drachmas, a goal of "+sim.GoalTarget+" residents and marble priced at "+sim.Price(5)+"."));
        TestDiplomacy(r);
        int tutorial=maps.First(m=>m.adventure=="housing").id;
        StartCity(new CitySave{map=tutorial,campaign=true},true);yield return null;
        r.steps.Add(new TestStep("tutorial",sim.data.campaign&&sim.Population==88&&sim.data.sites.Count(o=>o.key=="house")==11,"Restored "+sim.Population+" residents in "+sim.data.sites.Count(o=>o.key=="house")+" homes from the first tutorial save."));
        Write(testPath,System.Text.Encoding.UTF8.GetBytes(JsonUtility.ToJson(r,true)));Application.Quit(r.steps.All(a=>a.passed)?0:1);
    }
}
