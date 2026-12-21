using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public partial class AegeanGame {
    class SavedCity {
        public string path,name,description;
        public DateTime modified;
    }
    readonly List<SavedCity> namedCities=new List<SavedCity>();
    string foundingName="";
    int slotPage;
    string CityDirectory => Path.GetDirectoryName(savePath);
    bool HasNamedCities() => Directory.Exists(CityDirectory) &&
        Directory.EnumerateFiles(CityDirectory,"city-*.json*").Any(IsNamedCity);
    static bool IsNamedCity(string path) {
        string name=Path.GetFileName(path);
        if(name.EndsWith(".bak",StringComparison.Ordinal))name=name.Substring(0,name.Length-4);
        return name=="city.json" || name.Length==42 && name.StartsWith("city-",StringComparison.Ordinal) &&
            name.EndsWith(".json",StringComparison.Ordinal) && Guid.TryParseExact(name.Substring(5,32),"N",out _);
    }
    bool FoundNamed(CitySimulation city,string name) {
        string previous=savePath;
        var state=city.data;
        state.saveName=string.IsNullOrWhiteSpace(name)?city.Start.title:name.Trim();
        savePath=Path.Combine(CityDirectory,"city-"+Guid.NewGuid().ToString("N")+".json");
        if(!InstallCheckpoint(city)) {
            savePath=previous;
            page=atTitle?"welcome":"menu";
            Say(fileMessage);
            return false;
        }
        foundingName="";
        if(sim.Saga!=null || sim.Start.episode!=null || sim.Start.mode=="tutorial")page="adventure";
        return true;
    }
    IEnumerable<string> CitySlots() {
        if(!Directory.Exists(CityDirectory))return Enumerable.Empty<string>();
        return Directory.EnumerateFiles(CityDirectory,"city*.json*").Where(IsNamedCity)
            .Select(p=>p.EndsWith(".bak",StringComparison.Ordinal)?p.Substring(0,p.Length-4):p).Distinct();
    }
    SequenceRun SavedCampaignOverview() {
        // Chapter unlocks are cumulative. Keep each run's choices and cargo in its own slot.
        SequenceRun furthest=null;
        foreach(var path in CitySlots()) {
            var city=ValidGeneration(path)??ValidGeneration(path+".bak");
            if(city?.Start.episode==null)continue;
            var run=city.data.run;
            if(furthest==null || run.outcomes.Count>furthest.outcomes.Count)furthest=run;
        }
        return furthest;
    }
    void ChooseSave() {
        if(!IsNamedCity(savePath) || !HasNamedCities()) {
            if(atTitle)LoadGame(); else page="load";
            return;
        }
        namedCities.Clear();
        foreach(var path in CitySlots()) {
            var city=ValidGeneration(path)??ValidGeneration(path+".bak");
            var state=city?.data;
            string info=city==null?"Could not read this save":city.Saga!=null?
                "Atlantis  ·  "+(city.Saga.ended?"Completed Chronicle":city.Saga.Episode.title):
                city.Start.episode!=null?"Mycenae  ·  "+city.Start.episode.title:
                city.Atlantean?"Atlantis  ·  Refugee settlement":"Aegean  ·  "+city.Start.title;
            namedCities.Add(new SavedCity {path=path,name=string.IsNullOrEmpty(state?.saveName)?city?.Start.title??"Unavailable":state.saveName,
                description=info,modified=File.GetLastWriteTime(File.Exists(path)?path:path+".bak")});
        }
        namedCities.Sort((a,b)=>b.modified.CompareTo(a.modified));
        slotPage=0;
        fileMessage="";
        page="cities";
    }
    void CityList(float x,float y,float w) {
        T(new Rect(x,y,w,24),fileMessage.Length>0?fileMessage:atTitle?"Choose a city or completed Chronicle.":"Loading a save replaces unsaved changes in the current city.",15,Muted);
        y+=32;
        for(int i=slotPage*6;i<Math.Min(namedCities.Count,(slotPage+1)*6);i++) {
            var entry=namedCities[i];
            var rect=new Rect(x,y,w,60);
            Fill(rect,LightPaper);Edge(rect,Rule);
            T(new Rect(x+12,y+4,w-205,27),entry.name,19,Ink,true);
            T(new Rect(x+12,y+31,w-20,22),entry.description,14,TealInk);
            T(new Rect(x+w-200,y+6,188,22),entry.modified.ToString("yyyy-MM-dd   HH:mm:ss"),14,Muted,false,false,TextAnchor.MiddleRight);
            if(Hit(rect)) {
                var prior=savePath;
                savePath=entry.path;
                if(!LoadGame())savePath=prior;
                return;
            }
            y+=65;
        }
        if(slotPage>0 && B(new Rect(x,y,w*.45f,31),"Newer saves"))slotPage--;
        if(namedCities.Count>(slotPage+1)*6 && B(new Rect(x+w*.55f,y,w*.45f,31),"Older saves"))slotPage++;
    }
    void NameField(float x,float y,float w,string suggestion) {
        T(new Rect(x,y,114,30),"Save name",15,Ink,false,true);
        var style=new GUIStyle(GUI.skin.textField){font=body,fontSize=16,alignment=TextAnchor.MiddleLeft};
        foundingName=GUI.TextField(new Rect(x+115,y,w-115,31),foundingName,38,style);
        if(foundingName.Length==0)T(new Rect(x+122,y,w-132,31),suggestion,15,SandInk);
    }
}
