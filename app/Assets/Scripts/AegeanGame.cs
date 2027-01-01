using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public partial class AegeanGame:MonoBehaviour {
    public CitySimulation sim;CityView view;Camera cam;AudioSource music,fx;
    string tool="road", page="", notice="";int category, playlist,companyMask;
    string foundingCampaign;
    bool paused, rotated, muted, drag, startNewConfirm, musicWasBattle;
    double tick,walkDebt;
    float noticeUntil,anim,scale,screenW,screenH,rail,volume=.32f;
    Vector2 pointer,lastPointer; Vector2Int cell,dragStart;Site selected;
    CharacterFigure selectedCharacter,pressedCharacter;
    string clearHint;
    const float RightPanThreshold=5f;
    Vector2 rightPressPosition;
    bool rightPressedOnMap, rightPanStarted;
    string difficulty="Normal";
    int palettePage;
    static readonly string[] Months={"January","February","March","April","May","June","July","August","September","October","November","December"};
    string savePath;
    bool atTitle, allowQuit, hasSave;
    string fileMessage="";
#if AEGEAN_BUILD_CHECK
    bool automated => screenshot != null || testPath != null || replayAction != null;
    bool acceptInput => screenshot == null;
#else
    const bool automated = false;
    const bool acceptInput = true;
#endif
    partial void StartVerification();
    void Awake(){
        Application.runInBackground=true;
        QualitySettings.vSyncCount=0;Application.targetFrameRate=120;
        cam=GetComponent<Camera>();if(cam==null)cam=gameObject.AddComponent<Camera>();if(GetComponent<AudioListener>()==null)gameObject.AddComponent<AudioListener>();
        music=gameObject.AddComponent<AudioSource>();fx=gameObject.AddComponent<AudioSource>();music.playOnAwake=fx.playOnAwake=false;
        SetupAudio();
        Metrics();
        StartCity(CampaignCatalogue.Current.Start(CampaignCatalogue.Current.sequence.startId).NewCity("Normal"),true);
        string profile = Application.persistentDataPath;
        var arguments = Environment.GetCommandLineArgs();
        int index = Array.IndexOf(arguments,"--city-profile");
        if (index >= 0) {
            if (index + 1 >= arguments.Length || !Path.IsPathRooted(arguments[index+1]))
                throw new ArgumentException("--city-profile requires an absolute directory");
            profile = arguments[index+1];
        }
        savePath = Path.Combine(profile,"standalone","city.json");
        atTitle=true;page="welcome";
        StartVerification();
        ObserveSlot();
        RefreshSaveAvailability();
        if(!automated){
            Application.targetFrameRate=PlayerPrefs.GetInt("frameRate",120);
            muted=PlayerPrefs.GetInt("muted",0)!=0;
            volume=Mathf.Clamp01(PlayerPrefs.GetFloat("volume",.32f));
        }
        Application.wantsToQuit+=CanQuit;
    }
    void StartCity(CitySave state,bool found){
        InstallCity(new CitySimulation(state,found),found);
    }
    void InstallCity(CitySimulation city, bool found) {
        var state = city.data;
        if(!found && city.Adventure!=null)city.ValidateCampaign();
        var cityView=new CityView(city,cam,rail*scale);
        if(view!=null)view.Dispose();chapterSource.Stop();sim=city;sim.sound=Play;view=cityView;
        atTitle=false;mapFocus=null;regionSelection="";fileMessage="";noticeUntil=0;displayedQuotes.Clear();
        sim.blessingShown=(patron,site)=>view.Blessing(patron,site,anim);
        page="";selected=null;selectedCharacter=pressedCharacter=null;tool="road";category=0;companyMask=0;palettePage=0;tick=state.monthSeconds;walkDebt=state.stepSeconds;anim=0;rotated=paused=drag=false;rightPressedOnMap=false;
        guideDistrict=0;guideSelection=null;
        if (sim.Start.id=="kallipolis") tool="";
        startNewConfirm=false;
        if (city.Saga!=null && (city.Saga.failed || city.Saga.ended))page="adventure";
        else if (city.Start.episode != null && (found || state.run.lifecycle != "active")) page="adventure";
        else if(sim.Defeated){page="defeat";RefreshSaveAvailability();}
        else if(found && sim.Adventure!=null){page="adventure";Say(sim.Chapter.title);Briefing();}
        else if (sim.Lesson!=null) {
            tool="";
            if (found) page="adventure";
        }
    }
    void Metrics(){scale=Mathf.Clamp(Mathf.Min(Screen.width/1230f,Screen.height/785f),.55f,2.6f);screenW=Screen.width/scale;screenH=Screen.height/scale;rail=Mathf.Clamp(screenW*.205f,260,305);}
    void Update(){
        Metrics();float dt=Mathf.Min(.1f,Time.unscaledDeltaTime);
        if(acceptInput)HandleInput(dt);
#if AEGEAN_BUILD_CHECK
        if(replayAction==null)
#endif
            AdvanceCityTime(Time.unscaledDeltaTime*sim.data.speed*.01f);
        view.CameraMove(rail*scale);view.MovePeople(anim);view.DrawCompanies(anim);
        RefreshCharacterInspection();
        if(!automated&&!muted){
            bool battle=sim.data.raiders>0;
            PlayMusic(battle);
        }
        MixSound();
    }
    // A completed departure still owns its reserved cargo until the return or retreat.
    bool CheckpointLocked => sim.Start.episode!=null && sim.data.run.lifecycle!="ending" &&
        (sim.data.run.lifecycle!="active" || sim.CurrentGoal==null);
    void AdvanceCityTime(float elapsed) {
        if(paused || sim.Defeated || CheckpointLocked || (page!="" && page!="inspect"))return;
        // A failed checkpoint write can leave a completed voyage awaiting settlement on reload.
        if(sim.IslandComplete) {
            IslandCommit(c=>c.AdvanceIsland());
            return;
        }
        if(sim.Saga!=null && (sim.Saga.failed || sim.Saga.ended || (sim.Saga.Flood && !sim.IslandBusy)))return;
        const double step=1.0/30;
        const double epsilon=1e-9;
        double remaining=elapsed;
        while(remaining>epsilon && !sim.Defeated){
            double slice=System.Math.Min(remaining,System.Math.Min(step-walkDebt,8-tick));
            tick+=slice;walkDebt+=slice;remaining-=slice;
            anim+=(float)slice;
            if(walkDebt>=step-epsilon){
                walkDebt=0;
                sim.Walk((float)step);
            }
            if(tick>=8-epsilon){
                tick=0;
                if(sim.Saga?.Flood!=true)sim.TickMonth();
            }
            sim.data.monthSeconds=Mathf.Min((float)tick,7.9999995f);
            sim.data.stepSeconds=Mathf.Min((float)walkDebt,.03333333f);
            sim.CheckRaidDeadline();
            if(sim.Saga!=null && (sim.IslandComplete || sim.Saga.failed)) {
                if(sim.Saga.failed) { if(SaveGame())page="adventure"; }
                else IslandCommit(c=>c.AdvanceIsland());
                break;
            }
            if (sim.Start.episode != null && sim.data.run.lifecycle!="ending" && (sim.data.run.lifecycle == "failed" ||
                    sim.Start.episode.objectives.All(g => sim.data.run.active.fulfilled.Contains(g.id)))) {
                if (sim.data.run.lifecycle == "failed") {
                    if (SaveGame()) page = "adventure";
                } else CommitEpisodeResult();
                break;
            }
        }
        if(sim.changed.Count>0)view.SyncSites();
        if(sim.Defeated){page="defeat";tool="";companyMask=0;RefreshSaveAvailability();}
    }
    void RestartCoastalCity() {
        StartCity(sim.Adventure.NewCity(sim.data.difficulty),true);
    }
    bool OnMap(Vector2 p)=>p.x>=0&&p.x<screenW-rail&&p.y>52&&p.y<screenH-32;
    void HandleInput(float dt){
        if(sim.Defeated)return;
        pointer=new Vector2(Input.mousePosition.x/scale,(Screen.height-Input.mousePosition.y)/scale);cell=view.Pick(Input.mousePosition);
        if(page=="adventure" && sim.Start.mode=="tutorial" && Input.GetMouseButtonDown(1)){page="";drag=rightPressedOnMap=false;return;}
        if(Input.GetKeyDown(KeyCode.Escape)){if(page!="")ClosePanel();else if(tool!=""){tool="";selected=null;}else Open("menu");drag=rightPressedOnMap=false;return;}
        if(CheckpointLocked || page!=""&&page!="inspect"){drag=rightPressedOnMap=false;view.Highlight(0,0,1,1,true,false);return;}
        for(int i=0;i<5;i++){if(!Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha1+i)))continue;
            if(Input.GetKey(KeyCode.LeftControl)||Input.GetKey(KeyCode.RightControl))sim.data.bindings[i]=companyMask;
            if(Input.GetKey(KeyCode.LeftAlt)||Input.GetKey(KeyCode.RightAlt)){companyMask=sim.data.bindings[i];tool="";Say("Company group "+(i+1)+" selected.");}}
        if(Input.GetKeyDown(KeyCode.Space)||Input.GetKeyDown(KeyCode.P))paused=!paused;
        if(Input.GetKeyDown(KeyCode.LeftBracket))ChangeSpeed(-10);
        if(Input.GetKeyDown(KeyCode.RightBracket))ChangeSpeed(10);
        if(sim.Saga?.Flood!=true && Input.GetKeyDown(KeyCode.R)){if(tool=="")Choose("road");else rotated=!rotated;}
        if(sim.Saga?.Flood!=true && Input.GetKeyDown(KeyCode.H))Choose("house");
        if(Input.GetKeyDown(KeyCode.F5))SaveGame();
        if(Input.GetKeyDown(KeyCode.F9)){RequestLoad();return;}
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
        if(sim.Saga?.Flood==true || sim.Saga?.failed==true){tool="";return;}
        HandleMapGesture(pointer,Input.GetMouseButtonDown(0),Input.GetMouseButton(0),Input.GetMouseButtonUp(0),usingRightMouse);
    }
    void HandleMapGesture(Vector2 at,bool pressed,bool held,bool released,bool usingRightMouse=false){
        bool on=OnMap(at)&&!MapOverlayHit(at)&&!usingRightMouse;
        if(pressed&&on){
            dragStart=cell;drag=true;
            pressedCharacter=tool==""?CharacterAt(at):null;
        }
        if (tool == "clear") {
            HandleClearGesture(on, released);
            return;
        }
        var rule=tool!=""?sim.rules[tool]:null;
        bool preview=drag&&held&&!released&&on&&(tool=="road"||tool=="avenue");
        bool okay=rule!=null&&sim.CanPlace(tool,cell.x,cell.y,rotated,out _);
        view.Highlight(cell.x,cell.y,rotated?rule?.h??1:rule?.w??1,rotated?rule?.w??1:rule?.h??1,okay,on&&rule!=null&&!preview);
        if(preview)view.PreviewRoad(tool,PlacementPath(dragStart,cell),rotated);
        if(released&&drag){
            drag=false;if(!on)return;
            if(rule==null){
                var figure=pressedCharacter;
                pressedCharacter=null;
                if(figure!=null&&figure.Present&&(companyMask==0||figure.company!=null)){
                    InspectCharacter(figure);
                    if(figure.company!=null)SelectCompany(figure.company);
                    return;
                }
                if(page=="inspect"&&companyMask==0){Inspect(cell);return;}
                var company=sim.data.companies.FirstOrDefault(c=>Mathf.Abs(c.x-cell.x)<1.25f&&Mathf.Abs(c.z-cell.y)<1.25f);
                if(company!=null&&company.id<30)SelectCompany(company);
                else if(companyMask!=0){sim.Order(companyMask,cell);Say(sim.News);}else Inspect(cell);return;}
            if(dragStart!=cell&&(tool=="road"||tool=="wall"||tool=="avenue")){
                int n=0;string why="";
                foreach(var p in PlacementPath(dragStart,cell))if(sim.Place(tool,p.x,p.y,rotated,out why))n++;
                if(n>0){view.SyncSites();Say(n+" tiles placed.");}else Say(why);
            }else Act(cell);
        }
    }
    void HandleClearGesture(bool on, bool released) {
        var start = drag ? dragStart : cell;
        bool commit = drag && released;
        if (released) drag = false;
        clearHint = null;
        if (!on || commit) {
            view.Highlight(0,0,1,1,false,false);
            if (on && commit) {
                if (sim.ClearLand(start, cell, out var cleared, out var why)) {
                    view.RefreshClearedLand(cleared);
                    Say("Cleared " + ClearTargetName(cleared) + "  ·  " + cleared.cost + " dr");
                } else Say(why);
            }
            return;
        }
        var targets = sim.PreviewClear(start, cell);
        var min = Vector2Int.Min(start, cell);
        var max = Vector2Int.Max(start, cell);
        if (start == cell && sim.At(cell.x, cell.y) is Site site) {
            min = new Vector2Int(site.x, site.z);
            max = min + new Vector2Int(site.W - 1, site.H - 1);
        }
        bool affordable = sim.data.coins >= targets.cost;
        view.Highlight(min.x,min.y,max.x-min.x+1,max.y-min.y+1,targets.Count>0 && affordable,true);
        view.PreviewClear(targets);
        if (targets.Count > 0) {
            string action = affordable ? drag ? "Release to clear " : "Click to clear " : "Insufficient drachmas for ";
            clearHint = action + ClearTargetName(targets) + "  ·  " + targets.cost + " dr";
        }
    }
    static string ClearTargetName(CitySimulation.LandClearance targets) {
        if (targets.Count != 1) return targets.Count + " sites";
        return targets.woods.Count == 1 ? "woodland" : targets.sites.First().rule.label.ToLowerInvariant();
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
            if(rightPressedOnMap){drag=false;pressedCharacter=CharacterAt(at);}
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
                if(pressedCharacter!=null&&pressedCharacter.Present){
                    companyMask=0;InspectCharacter(pressedCharacter);
                }
                else if(tool!=""||companyMask!=0){tool="";companyMask=0;selected=null;selectedCharacter=null;page="";}
                else Inspect(cell);
            }
            pressedCharacter=null;
        }
        return true;
    }
    void Pan(float h,float v,float dt){var east=cam.transform.right;var north=new Vector3(-east.z,0,east.x);var d=(east*h+north*v)*view.zoom*dt*1.2f;view.center+=new Vector2(d.x,d.z);}
    void Act(Vector2Int p){if(tool=="")return;if(sim.Place(tool,p.x,p.y,rotated,out var why)){view.SyncSites();Say(sim.rules[tool].label+"  ·  "+sim.rules[tool].cost+" dr");}else Say(why);}
    void Choose(string key){drag=false;companyMask=0;tool=key;selected=null;selectedCharacter=pressedCharacter=null;page="";if(key!="clear")category=sim.rules[key].group;clearHint=null;noticeUntil=0;rotated=false;Play(CityCue.Inspect);}
    void SelectCompany(Company company){
        if(company.id>=30)return;
        int bit=1<<company.id;
        companyMask=Input.GetKey(KeyCode.LeftShift)?companyMask^bit:bit;
        Say(companyMask==0?"Company selection cleared.":"Click ground to move the selected companies.");
    }
    CharacterFigure CharacterAt(Vector2 at){
        return view.PickCharacter(new Vector2(at.x*scale,Screen.height-at.y*scale),3*scale);
    }
    void InspectCharacter(CharacterFigure figure){
        selectedCharacter=figure;selected=null;tool="";page="inspect";
        Play(CityCue.Inspect);
    }
    void RefreshCharacterInspection(){
        if(page!="inspect")selectedCharacter=null;
        if(selectedCharacter!=null&&!selectedCharacter.Present){
            Say(selectedCharacter.design.name+" has left the scene.");
            selectedCharacter=null;page="";
        }
        view.MarkCharacter(selectedCharacter);
        if(selectedCharacter==null&&page!="characters")view.CloseCharacterPreview();
    }
    void Inspect(Vector2Int p){
        guideSelection=null;
        selectedCharacter=null;
        var site=sim.At(p.x,p.y);
        if(site!=null){selected=site;page="inspect";tool="";SoundAt(p,true);return;}
        selected=null;page="";
        Say(sim.land.Get(p.x,p.y).ToString()+"  ·  "+p.x+", "+p.y);
    }
    void ChangeSpeed(int delta){sim.data.speed=Mathf.Clamp(sim.data.speed+delta,10,100);Say("Game speed "+sim.data.speed+"%");}
    void Say(string s){notice=s;noticeUntil=Time.realtimeSinceStartup+3.6f;}
    string PlaceName => sim.Start.episode?.period.Split('·')[0].Trim() ?? sim.Start.title;
    void FinishEpisode() {
        if (sim.Adventure != null && sim.AdvanceCampaign()) {
            page = "adventure";
            Briefing();
        }
    }
}
