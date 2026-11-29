using System;
using System.Linq;
using UnityEngine;

[Serializable] class TutorialTown { public int funds,year,month,episode,wages;public Site[] plots;public int[] roads; }
public partial class CitySimulation {
    bool RestoreTutorial(){
        var source=Resources.Load<TextAsset>("Maps/tutorial"+data.map);if(source==null)return false;
        var town=JsonUtility.FromJson<TutorialTown>(source.text);
        data.coins=town.funds;data.year=town.year;data.month=town.month;
        TutorialOpeningEpisode=town.episode;
        data.wageAdjustment=town.wages;
        if(data.campaign)data.episode=town.episode;
        foreach(var plot in town.plots){
            if(!rules.TryGetValue(plot.key,out var r))continue;plot.rule=r;plot.health=100;
            bool overlap=false;for(int z=plot.z;z<plot.z+plot.H;z++)for(int x=plot.x;x<plot.x+plot.W;x++)if(At(x,z)!=null)overlap=true;
            if(overlap)continue;data.sites.Add(plot);Mark(plot,plot);changed.Add(plot);
            if(plot.stored!=null)for(int i=0;i<plot.stored.Length;i++)data.goods[i]+=plot.stored[i];
        }
        foreach(int i in town.roads){int x=i%land.size,z=i/land.size;if(At(x,z)==null)Add("road",x,z);}
        var homes=data.sites.Where(s=>s.key=="house").ToList();
        if(homes.Count>0){data.cx=(float)homes.Average(s=>s.x);data.cz=(float)homes.Average(s=>s.z);}else{data.cx=data.cz=114;}
        return true;
    }
}

[Serializable] class TutorialStep {
    public string title, text, overlay;
}

[Serializable] class TutorialLesson {
    public string map, title;
    public TutorialStep[] steps, later, colony;

    public TutorialStep[] Pages(CitySimulation city) {
        if (city.Scenario.parent != city.data.map && colony != null && colony.Length > 0) return colony;
        if (later != null && later.Length > 0 && city.data.episode > city.TutorialOpeningEpisode) return later;
        return steps;
    }
}

[Serializable] class TutorialCatalog { public TutorialLesson[] lessons; }

public partial class CitySimulation {
    public int TutorialOpeningEpisode { get; private set; }
    void ReadTutorialStart() {
        var source = Resources.Load<TextAsset>("Maps/tutorial" + data.map);
        if (source == null) return;
        TutorialOpeningEpisode = JsonUtility.FromJson<TutorialTown>(source.text).episode;
        if (data.episode < TutorialOpeningEpisode) {
            data.episode = TutorialOpeningEpisode;
            data.episodeMonth = 0;
            data.eventsSeen.Clear();
            Array.Clear(data.reserved, 0, data.reserved.Length);
        }
    }
}

public partial class AegeanGame {
    TutorialLesson[] lessons;
    int pendingLesson = -1;
    string catalogOrigin = "menu";
    string tutorialOverlay;

    int LessonIndex(int map) {
        if (map < 0 || maps[map].kind != 2) return -1;
        string name = maps[map].adventure;
        return Array.FindIndex(lessons, lesson => lesson.map == name);
    }
    int ActiveLesson => sim.data.campaign ? LessonIndex(sim.data.map) : -1;

    void OpenTutorials(string origin) {
        catalogOrigin = origin;
        page = "tutorials";
        pendingLesson = -1;
    }

    void StartLesson(int index, string level, int chosenMap = -1) {
        var map = chosenMap >= 0 ? maps[chosenMap] : maps.First(m => m.adventure == lessons[index].map && m.colony == 0);
        var previous = sim.data.tutorialReturn;
        if (ActiveLesson < 0) {
            sim.data.cx = view.center.x;
            sim.data.cz = view.center.y;
            sim.data.zoom = view.zoom;
            previous = JsonUtility.ToJson(sim.data);
        }
        StartCity(new CitySave {map = map.id, difficulty = level, campaign = true, tutorialReturn = previous}, true);
        pendingLesson = -1;
    }

    void ExitTutorial() {
        var original = sim.data.tutorialReturn;
        if (string.IsNullOrEmpty(original)) {
            // A tutorial saved by an earlier release has no previous city.
            StartCity(new CitySave(),true);
            OpenTutorials("menu");
            return;
        }
        StartCity(JsonUtility.FromJson<CitySave>(original), false);
    }

    Rect OverlayKey => new Rect(16,145,235,56);

    float OverlayAmount(Site site) {
        switch(tutorialOverlay){
            case "Water": return site.water/12f;
            case "Food": return site.food/12f;
            case "Fleece": return site.fleece/16f;
            case "Olive oil": return site.oil/16f;
            case "Culture": return site.culture/80f;
            case "Health": return site.health/100f;
            case "Appeal": return Mathf.InverseLerp(-30,60,sim.Appeal(site));
            case "Hazards": return Mathf.Max(site.risk,site.wear)/500f;
            default: return 0;
        }
    }

    void DrawTutorialOverlay(float side) {
        if(tutorialOverlay==null || (page!="" && page!="inspect"))return;
        bool hazards=tutorialOverlay=="Hazards";
        if(Event.current.type==EventType.Repaint){
            foreach(var site in sim.data.sites){
                if(hazards ? site.rule.fire==0 && site.rule.damage==0 : site.key!="house" && site.key!="elite")continue;
                var pos=cam.WorldToScreenPoint(new Vector3(site.x+(site.W-1)*.5f,sim.land.Y(site.x,site.z)+1f,site.z+(site.H-1)*.5f));
                float x=pos.x/scale, y=(Screen.height-pos.y)/scale;
                if(pos.z<0 || x<7 || x>side-7 || y<86 || y>screenH-35)continue;
                float value=Mathf.Clamp01(OverlayAmount(site));
                float height=3+value*25;
                Fill(new Rect(x-5,y-height-2,10,height+4),DeepInk);
                Fill(new Rect(x-3,y-height,6,height),hazards?new Color(.98f,.51f,.25f):Bright);
            }
        }
        var key=OverlayKey;
        Fill(key,Ink);Edge(key,Brass);
        T(new Rect(key.x+9,key.y+4,key.width-85,21),tutorialOverlay,16,Bone,true);
        T(new Rect(key.x+9,key.y+26,key.width-16,22),hazards?"Taller bars show higher risk.":"Taller bars show higher levels.",12,Bone);
        if(B(new Rect(key.xMax-75,key.y+4,68,22),"Hide view",true))tutorialOverlay=null;
    }

    void TutorialList(float x, float y, float w) {
        const float gap = 18;
        float col = (w-gap)/2;
        for (int i=0; i<lessons.Length; i++) {
            int row = i%8;
            float left = x+(i/8)*(col+gap);
            if(row==0) T(new Rect(left,y,col,28),i==0?"Beginning tutorials":"Advanced tutorials",19,Ink,true);
            if(B(new Rect(left,y+38+row*37,col,31),lessons[i].title,false,pendingLesson==i)) pendingLesson=i;
        }
        y+=348;
        if(B(new Rect(x,y,w*.32f,34),"Back"))page=catalogOrigin;
        if(pendingLesson>=0 && B(new Rect(x+w*.48f,y,w*.52f,34),"Start tutorial",true))
            StartLesson(pendingLesson,sim.data.difficulty);
    }

    void TutorialGuide(float x, float y, float w) {
        int index = ActiveLesson;
        var lesson = lessons[index];
        var pages = lesson.Pages(sim);
        var state = sim.data;
        state.tutorialStep = Mathf.Clamp(state.tutorialStep,0,pages.Length-1);
        var step = pages[state.tutorialStep];
        T(new Rect(x,y,w,34),lesson.title,25,Ink,true);
        y+=38;
        string location = PlaceName;
        T(new Rect(x,y,w,21),(index<8?"Beginning":"Advanced")+" tutorial   ·   "+location,13,Muted);
        y+=34;
        Fill(new Rect(x,y,w,130),LightPaper);
        T(new Rect(x+12,y+6,w-24,20),"Step "+(state.tutorialStep+1)+" of "+pages.Length,12,Muted,false,true);
        T(new Rect(x+12,y+29,w-24,30),step.title,21,Ink,true);
        T(new Rect(x+12,y+62,w-24,62),step.text,15,Ink,false,false,TextAnchor.UpperLeft,true);
        y+=137;
        if(state.tutorialStep>0 && B(new Rect(x,y,w*.24f,28),"Previous step"))state.tutorialStep--;
        if(state.tutorialStep+1<pages.Length && B(new Rect(x+w*.26f,y,w*.24f,28),"Next step"))state.tutorialStep++;
        if(!string.IsNullOrEmpty(step.overlay) && B(new Rect(x+w*.51f,y,w*.23f,28),"See "+step.overlay.ToLowerInvariant())){
            tutorialOverlay=step.overlay;
            page="";
        }
        if(B(new Rect(x+w*.75f,y,w*.25f,28),"Practice in the city",true)){
            tutorialOverlay=null;
            page="";
        }
        y+=42;
        var goals = sim.Episode.goals;
        if(state.won) T(new Rect(x,y,w,24),"Tutorial goal completed",16,TealInk,false,true);
        else if(goals.Length==0) T(new Rect(x,y,w,24),"Open practice · Move on when you are ready.",14,Muted);
        else for(int i=0; i<goals.Length; i++) {
            var g=goals[i];
            int target=sim.Target(g), value=sim.Progress(g,i);
            T(new Rect(x,y,w*.67f,23),sim.Describe(g),14,Ink);
            T(new Rect(x+w*.67f,y,w*.14f,23),Math.Min(value,target)+" / "+target,13,Muted);
            if(g.type==14 && value<target && B(new Rect(x+w*.82f,y,w*.18f,22),"Set aside"))sim.SetAside(i);
            y+=25;
        }
        if(state.won||goals.Length==0)y+=26;
        if(sim.EpisodeReady && B(new Rect(x,y,w*.42f,26),"Continue episode",true)){FinishEpisode();return;}
        if(state.requestQty>0 && B(new Rect(x+w*.45f,y,w*.55f,26),"Send "+state.requestQty+" "+sim.RequestLabel)){sim.FulfillRequest();Say(sim.News);}
        float bottom = (screenH+578)/2-82;
        Line(x,bottom-10,w,Rule);
        float cw=(w-18)/4;
        if(index>0 && B(new Rect(x,bottom,cw,28),"Previous tutorial")){StartLesson(index-1,state.difficulty);return;}
        if(B(new Rect(x+cw+6,bottom,cw,28),"Choose tutorial")){OpenTutorials("adventure");return;}
        bool confirm = pendingLesson==index;
        if(B(new Rect(x+2*(cw+6),bottom,cw,28),confirm?"Confirm restart":"Restart tutorial")){
            if(confirm){StartLesson(index,state.difficulty);return;}
            pendingLesson=index;
        }
        if(index+1<lessons.Length && B(new Rect(x+3*(cw+6),bottom,cw,28),"Next tutorial")){StartLesson(index+1,state.difficulty);return;}
        if(B(new Rect(x,bottom+34,cw,26),"Other cities"))page="world";
        if(B(new Rect(x+3*(cw+6),bottom+34,cw,26),"Exit tutorial"))ExitTutorial();
    }
}
