using System;
using System.Linq;
using UnityEngine;

[Serializable] class TutorialTown { public int funds,year,month;public Site[] plots;public int[] roads; }
public partial class CitySimulation {
    bool RestoreTutorial(){
        var source=Resources.Load<TextAsset>("Maps/tutorial"+data.map);if(source==null)return false;
        var town=JsonUtility.FromJson<TutorialTown>(source.text);
        data.coins=town.funds;data.year=town.year;data.month=town.month;
        foreach(var plot in town.plots){
            if(!rules.TryGetValue(plot.key,out var r))continue;plot.rule=r;plot.health=100;plot.food=plot.water=8;plot.vendors=plot.key=="market"?7:0;
            bool overlap=false;for(int z=plot.z;z<plot.z+plot.H;z++)for(int x=plot.x;x<plot.x+plot.W;x++)if(At(x,z)!=null)overlap=true;
            if(overlap)continue;data.sites.Add(plot);Mark(plot,plot);changed.Add(plot);
        }
        foreach(int i in town.roads){int x=i%land.size,z=i/land.size;if(At(x,z)==null)Add("road",x,z);}
        var homes=data.sites.Where(s=>s.key=="house").ToList();
        if(homes.Count>0){data.cx=(float)homes.Average(s=>s.x);data.cz=(float)homes.Average(s=>s.z);}else{data.cx=data.cz=114;}
        return true;
    }
}

public partial class AegeanGame {
    static readonly string[] Lessons={"housing","food","agora","culture","hygiene","goods","oliveoil","firstcity","interface","trade","palace","warrior","sanctuary","colony","peacewar","bigcity"};
    static readonly string[] Advice={
        "Extend a road and zone common housing beside it. Inspect a house after families arrive to check its population and supplies.",
        "Connect a food producer and granary to the same road. Inspect the city ledger after the harvest.",
        "Inspect the agora and open a food stall. Watch the peddler reach a house that needs food.",
        "Connect a college and podium. Add gardens beside homes and inspect their culture as walkers pass.",
        "Give the neighborhood a fountain, a maintenance office and an infirmary connected by roads.",
        "Raise sheep near a carding shed. Connect a storehouse and open a fleece stall at the agora.",
        "Plant olive trees beside a growers’ lodge, then connect an olive press and storehouse.",
        "Grow homes by supplying food, water, culture and goods. Check your housing target in the ledger.",
        "Pan, zoom and use the overview to visit a different part of the city. Select the ledger to inspect work, food and money.",
        "Connect a trading post, choose a partner under Other cities and export a good that partner buys.",
        "Connect the palace to the city roads. Inspect it to muster the men supported by the city's homes.",
        "Supply elite housing with armor and horses. Muster defenders at the palace, select a company and click its destination.",
        "Inspect the city's sanctuary to see which patron it honors. A staffed sanctuary can answer a prayer.",
        "Open the adventure ledger and set goods aside. Completing the parent city's objectives opens its colony.",
        "Inspect Other cities, support a defense force and compare the strength required for expeditions.",
        "Use the overview to move between neighborhoods. Follow shortages from the houses back to the agora and producers."
    };
    string LessonHint(string name){int i=Array.IndexOf(Lessons,name);return i>=0?Advice[i]:"Explore the settlement.";}
    void NextLesson(){
        int i=Array.IndexOf(Lessons,maps[sim.data.map].adventure);
        if(i<0||i+1>=Lessons.Length){page="new";return;}
        var next=maps.First(m=>m.adventure==Lessons[i+1]&&m.colony==0);
        StartCity(new CitySave{map=next.id,difficulty=sim.data.difficulty,campaign=true},true);
    }
}
