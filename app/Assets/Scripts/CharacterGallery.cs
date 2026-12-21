using System.Linq;
using UnityEngine;

public partial class AegeanGame {
    string[] characterGroups;
    int galleryGroup,galleryIndex,galleryMotion;
    float galleryAngle=153;
    Vector2 galleryScroll;

    static readonly string[] IslandCast={"Atalanta","Jason","Perseus","Odysseus","Hera","Atlas","Talos","Sparti","Amazon","Scylla","Kraken","Chimera","Cerberus","Dragon"};
    void CharacterGallery(float x,float y,float w){
        if (characterGroups == null) characterGroups = CityCharacters.All.Select(f => f.group).Distinct().Concat(new[]{"Atlantis"}).ToArray();
        float tab=(w-5*(characterGroups.Length-1))/characterGroups.Length;
        for(int i=0;i<characterGroups.Length;i++){
            if(B(new Rect(x+i*(tab+5),y,tab,29),characterGroups[i],false,galleryGroup==i)&&galleryGroup!=i){
                galleryGroup=i;galleryIndex=galleryMotion=0;galleryScroll=Vector2.zero;
            }
        }
        var figures=CityCharacters.All.Where(f=>f.group==characterGroups[galleryGroup]).ToArray();
        bool legends=characterGroups[galleryGroup]=="Atlantis";
        if(legends)figures=IslandCast.Select((name,i)=>new CharacterDesign { name=name,clips=i<9?new[]{"Walk","Battle"}:new[]{"Guard"} }).ToArray();
        y+=40;const float left=182;
        var list=new Rect(x,y,left,392);
        galleryScroll=GUI.BeginScrollView(list,galleryScroll,new Rect(0,0,left-19,figures.Length*32));
        for(int i=0;i<figures.Length;i++){
            if(B(new Rect(0,i*32,left-21,29),figures[i].name,false,i==galleryIndex)&&galleryIndex!=i){
                galleryIndex=i;galleryMotion=0;
            }
        }
        GUI.EndScrollView();
        var design=figures[galleryIndex];x+=left+13;w-=left+13;
        T(new Rect(x,y,w-85,29),design.name,23,Ink,true);
        if(B(new Rect(x+w-77,y,35,26),"↶"))galleryAngle-=45;
        if(B(new Rect(x+w-38,y,35,26),"↷"))galleryAngle+=45;
        y+=35;var frame=new Rect(x,y,w,264);Fill(frame,CityMesh.C("e4dbc2"));
        if(Event.current.type==EventType.Repaint){
            var portrait=legends?view.ShowLegend(design.name,galleryMotion==1,galleryAngle,Time.unscaledTime):view.ShowCharacter(design,design.clips[galleryMotion],galleryAngle,Time.unscaledTime);
            Texture(frame,portrait);
        }
        Edge(frame,Rule);y+=274;
        int count=design.clips.Length;
        float cw=(w-10)/3;
        for(int i=0;i<count;i++){
            if(B(new Rect(x+(i%3)*(cw+5),y+i/3*29,cw,25),design.clips[i],false,i==galleryMotion))galleryMotion=i;
        }
    }
}
