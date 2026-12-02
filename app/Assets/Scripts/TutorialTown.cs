using System.Linq;
using UnityEngine;

[System.Serializable] public class TutorialLesson {
    public string id, title;
    public string[] objectives, instructions;
}

public partial class CitySimulation {
    public TutorialLesson Lesson => Start.lesson;
    public string TutorialObjective => Lesson.objectives[data.tutorialStep];

    Site LessonSite(string key) {
        var plot = Start.layout.sites.First(p=>p.key==key);
        var site = At(plot.x,plot.z);
        return site?.key==key ? site : null;
    }

    internal Site LessonHome => LessonSite("house");
    internal Site LessonAgora => LessonSite("market");
    bool ConnectedToLessonStreet(Site home) => home.net>=0 && LessonAgora?.net==home.net;

    void ObserveTutorialRoad() {
        if (Lesson==null || data.tutorialStep!=0) return;
        var home = LessonHome;
        if (home==null || !ConnectedToLessonStreet(home) || ReservedPlaces(home)==0) return;
        data.tutorialRoadConnected=true;
        data.tutorialStep=1;
    }

    void ObserveTutorialArrival(Site home) {
        if (Lesson==null || data.tutorialStep!=1 || home!=LessonHome || !ConnectedToLessonStreet(home)) return;
        data.tutorialHouseholdArrived=true;
        data.tutorialStep=2;
    }

    void ObserveTutorialDelivery(Site home) {
        if (Lesson==null || data.tutorialStep!=2 || home!=LessonHome || home.people<=0) return;
        data.tutorialFoodDelivered=true;
        data.tutorialCompleted=true;
        data.tutorialStep=3;
    }

    void ValidateTutorialProgress() {
        int step = data.tutorialStep;
        CampaignCatalogue.Require(step>=0 && step<=(Lesson==null ? 0 : 3) &&
            data.tutorialRoadConnected==(step>=1) && data.tutorialHouseholdArrived==(step>=2) &&
            data.tutorialFoodDelivered==(step==3) && data.tutorialCompleted==(step==3),"Invalid saved tutorial progress");
    }

    void StockTutorialGranary() {
        // These loads were put away before founding. The first households will staff the granary.
        var granary = LessonSite("granary");
        for (int i=0;i<Goods.Length;i++) if (IsFood(i)) granary.stored[i]=data.goods[i];
    }
}

public partial class AegeanGame {
    void DrawLessonStatus(Rect area) {
        var state = sim.data;
        T(new Rect(area.x+12,area.y+4,240,18),state.tutorialCompleted ? "TUTORIAL COMPLETE" : "CURRENT LESSON  ·  "+(state.tutorialStep+1)+" / 3",11,Brass,false,true);
        T(new Rect(area.x+12,area.y+23,240,40),sim.TutorialObjective,15,Bone,true,false,TextAnchor.UpperLeft,true);
        if (page!="" && page!="inspect") return;
        var home = sim.LessonHome;
        var agora = sim.LessonAgora;
        if (state.tutorialStep==0 && (tool=="road" || (home!=null && selected==home)))
            DrawLessonMarker(sim.Start.layout.target,"Road gap");
        else if (state.tutorialStep==2 && agora!=null && (agora.vendors&1)==0)
            DrawLessonMarker(agora.Center,"Agora");
        else if (home!=null && !state.tutorialCompleted)
            DrawLessonMarker(home.Center,home.awaitingHousehold ? "Housing plot" : "Household");
    }

    void DrawLessonMarker(Vector2 tile,string label) {
        var point = cam.WorldToScreenPoint(new Vector3(tile.x,sim.land.Y(Mathf.RoundToInt(tile.x),Mathf.RoundToInt(tile.y)),tile.y));
        float x=point.x/scale, y=(Screen.height-point.y)/scale;
        var rect = new Rect(x-46,y-47,92,20);
        if (point.z<=0 || rect.x<0 || rect.xMax>=screenW-rail || rect.y<54 || y+5>=screenH-32) return;
        Fill(rect,DeepInk); Edge(rect,Brass); T(rect,label,12,Bone,false,true,TextAnchor.MiddleCenter);
        Fill(new Rect(x-1,rect.yMax,2,22),Brass); Edge(new Rect(x-4,y-4,8,8),Brass);
    }

    void TutorialGuide(float x,float y,float w) {
        var lesson = sim.Lesson;
        T(new Rect(x,y,w,40),lesson.title,22,Ink,true);
        T(new Rect(x,y+44,w,42),sim.TutorialObjective,18,Ink,true,false,TextAnchor.UpperLeft,true);
        T(new Rect(x,y+90,w,113),lesson.instructions[sim.data.tutorialStep],16,Ink,false,false,TextAnchor.UpperLeft,true);
        if (B(new Rect(x,y+209,w,35),"Return to city",true)) page="";
        if (B(new Rect(x,y+253,w,32),"Restart tutorial")) StartCity(sim.Start.NewCity(sim.data.difficulty),true);
    }
}
