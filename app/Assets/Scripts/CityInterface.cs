using System;
using System.Linq;
using System.IO;
using UnityEngine;

public partial class AegeanGame {
    static readonly Color Ink=CityMesh.C("203d40"), Navy=CityMesh.C("193638"), DeepInk=CityMesh.C("132e31"), Paper=CityMesh.C("f1e7cd"), LightPaper=CityMesh.C("faf3df"), SandInk=CityMesh.C("b4a78a"), Muted=CityMesh.C("64736b"), Brass=CityMesh.C("caa966"), Bright=CityMesh.C("f4d293"), Bone=CityMesh.C("eee8d4"), TealInk=CityMesh.C("41615a"), Rule=CityMesh.C("cdbf9e");
    string[] groups={"Civic","Food","Industry","Culture","Defense"};
    string[] groupHead={"Civic works","Food & markets","Industry & trade","Culture & faith","City defenses"};
    Font serif,body;GUIStyle textStyle;Texture2D lettering; MetricsFile letteringMetrics;
    [Serializable] class MetricsFile {
        public string alphabet;
        public int cellWidth, cellHeight, columns, tracking, space;
        public int[] widths;
    }
    void Prepare(){
        if(textStyle!=null)return;
        var installed = Font.GetOSInstalledFontNames();
        Font ChooseFont(int size, params string[] families) {
            string family = families.FirstOrDefault(name => installed.Contains(name,StringComparer.OrdinalIgnoreCase));
            return family == null ? GUI.skin.font : Font.CreateDynamicFontFromOSFont(family,size);
        }
        serif = ChooseFont(24,"Georgia","Times New Roman","Times");
        body = ChooseFont(16,"Avenir Next","Helvetica Neue","Segoe UI","Arial");
        textStyle=new GUIStyle(GUI.skin.label){padding=new RectOffset(0,0,0,0),margin=new RectOffset(0,0,0,0)};
        lettering = Resources.Load<Texture2D>("CityType");
        letteringMetrics = JsonUtility.FromJson<MetricsFile>(Resources.Load<TextAsset>("TypeMetrics").text);
        if (lettering == null || letteringMetrics.widths.Length != letteringMetrics.alphabet.Length ||
            lettering.width != letteringMetrics.cellWidth * letteringMetrics.columns ||
            lettering.height < letteringMetrics.cellHeight * Mathf.CeilToInt((float)letteringMetrics.alphabet.Length / letteringMetrics.columns))
            throw new InvalidDataException("Invalid harbor inscription atlas or TypeMetrics.");
    }
    void Fill(Rect r,Color c){var old=GUI.color;GUI.color=c;GUI.DrawTexture(r,Texture2D.whiteTexture);GUI.color=old;}
    void T(Rect r,string s,int size,Color color,bool title=false,bool bold=false,TextAnchor anchor=TextAnchor.MiddleLeft,bool wrap=false){
        textStyle.font=title?serif:body;textStyle.fontSize=size;textStyle.fontStyle=bold?FontStyle.Bold:FontStyle.Normal;textStyle.alignment=anchor;textStyle.normal.textColor=color;textStyle.wordWrap=wrap;textStyle.clipping=TextClipping.Clip;
        GUI.Label(r,s,textStyle);
    }
    void Line(float x,float y,float w,Color c)=>Fill(new Rect(x,y,w,1),c);
    void Edge(Rect r,Color c){Line(r.x,r.y,r.width,c);Line(r.x,r.yMax-1,r.width,c);Fill(new Rect(r.x,r.y,1,r.height),c);Fill(new Rect(r.xMax-1,r.y,1,r.height),c);}
    bool Hit(Rect r)=>GUI.Button(r,GUIContent.none,GUIStyle.none);
    bool B(Rect r,string s,bool dark=false,bool active=false){
#if AEGEAN_BUILD_CHECK
        if (checkButton == s && Event.current.type == EventType.Repaint) {
            checkButtonCenter = r.center;
            checkButtonEnabled = GUI.enabled;
        }
#endif
        if(!GUI.enabled){Fill(r,Paper);Edge(r,Rule);T(r,s,14,Muted,false,false,TextAnchor.MiddleCenter);return false;}
        bool hover=r.Contains(Event.current.mousePosition);Fill(r,active?TealInk:dark?(hover?TealInk:Ink):(hover?LightPaper:Paper));Edge(r,dark||active?Brass:Rule);
        T(r,s,14,dark||active?Bone:Ink,false,true,TextAnchor.MiddleCenter);return Hit(r);
    }
    void Texture(Rect r,Texture texture){if(texture!=null)GUI.DrawTexture(r,texture,ScaleMode.ScaleToFit,true);}
    void Coin(float x,float y,float size){
        for(int row=0;row<9;row++){
            float inset=Mathf.Abs(row-4)*size*.09f;
            Fill(new Rect(x+inset,y+row*size/9,size-2*inset,size/9+.4f),row<2?Bright:Brass);
        }
        Fill(new Rect(x+size*.43f,y+size*.24f,size*.13f,size*.5f),Navy);
    }
    void Emblem(float x,float y,float sz){
        var color=Bright;Line(x+sz*.14f,y+sz*.34f,sz*.73f,color);Fill(new Rect(x+sz*.12f,y+sz*.72f,sz*.76f,sz*.08f),color);
        for(int i=0;i<4;i++)Fill(new Rect(x+sz*(.18f+.175f*i),y+sz*.39f,sz*.08f,sz*.3f),color);
        for(int i=0;i<8;i++)Fill(new Rect(x+sz*(.12f+i*.046f),y+sz*(.31f-i*.022f),sz*(.76f-i*.092f),sz*.045f),color);
    }
    void Glyphs(float x,float y,string s,float factor,float maxW){
        var metrics = letteringMetrics;
        string label = s.ToUpperInvariant();
        int advance = 0;
        foreach (char ch in label) {
            int index = metrics.alphabet.IndexOf(ch);
            advance += index < 0 ? metrics.space : metrics.widths[index] + metrics.tracking;
        }
        factor = Mathf.Min(factor,(maxW-x)/Mathf.Max(1,advance));
        foreach (char ch in label) {
            int index = metrics.alphabet.IndexOf(ch);
            if (index < 0) { x += metrics.space * factor; continue; }
            int width = metrics.widths[index];
            float u = index % metrics.columns * metrics.cellWidth / (float)lettering.width;
            float v = 1f - (index / metrics.columns + 1) * metrics.cellHeight / (float)lettering.height;
            var uv = new Rect(u, v, width / (float)lettering.width, metrics.cellHeight / (float)lettering.height);
            GUI.DrawTextureWithTexCoords(new Rect(x,y,width*factor,metrics.cellHeight*factor),lettering,uv,true);
            x += (width + metrics.tracking) * factor;
        }
    }
    void OnGUI(){
        if(sim==null||view==null)return;Prepare();Metrics();GUI.matrix=Matrix4x4.Scale(new Vector3(scale,scale,1));
#if AEGEAN_BUILD_CHECK
        if(testPointerEvent!=null && Event.current.type==EventType.Layout){DrawTestPointerEvent();return;}
#endif
        DrawInterface();
    }
    void DrawInterface(){
        if(sim.Defeated && !atTitle){
            var box=new Rect((screenW-520)/2,(screenH-235)/2,520,235);
            Fill(box,Paper);Edge(box,Brass);
            float x=box.x+22,y=box.y+18,w=box.width-44;
            T(new Rect(x,y,w,37),"Pylian Harbor has fallen",25,Ink,true);
            T(new Rect(x,y+48,w,44),sim.ProgressRecord.raid=="sacked"?"The Sea Peoples sacked the harbor.":"Your last defending company fell while the raiders still held the field.",16,Ink,false,false,TextAnchor.UpperLeft,true);
            if(B(new Rect(x,y+100,w,31),"Restart The Coastal Watch"))RestartCoastalCity();
            if(B(new Rect(x,y+137,w,31),"Return to saved city"))LoadGame();
            T(new Rect(x,y+174,w,36),fileMessage,13,Muted,false,false,TextAnchor.UpperLeft,true);
            return;
        }
        if(atTitle){
            GUI.enabled = page == "welcome";
            WelcomePanel();
            GUI.enabled = true;
            if (atTitle && page != "welcome") Modal();
            return;
        }
        if (CheckpointLocked && page=="") {
            Fill(new Rect(0,0,screenW,52),DeepInk);
            T(new Rect(20,5,screenW-360,42),sim.Start.episode.title,24,Bone,true);
            if (B(new Rect(screenW-320,10,180,31),"Campaign panel")) Open("adventure");
            if (B(new Rect(screenW-130,10,115,31),"Menu")) Open("menu");
            return;
        }
        float side=screenW-rail;
        GUI.enabled=page==""||page=="inspect";
        Top(side);
        Sidebar(side);MapHud(side);
        GUI.enabled=true;
        if(page!=""&&page!="inspect")Modal();

    }
    void Top(float side){
        Fill(new Rect(0,0,screenW,52),DeepInk);Line(0,50,screenW,Brass);Emblem(14,6,36);
        T(new Rect(59,5,194,41),"Aegean Cities",25,Bone,true);Fill(new Rect(235,12,1,28),TealInk);
        float x=254;Coin(x,16,18);T(new Rect(x+25,4,125,26),sim.data.coins.ToString("N0"),19,Bone,false,true);T(new Rect(x+25,27,120,16),"DRACHMAS",9,Brass,false,true);
        x+=137;T(new Rect(x,4,86,26),sim.Population.ToString("N0"),19,Bone,false,true);T(new Rect(x,27,100,16),"RESIDENTS",9,Brass,false,true);
        x+=108;T(new Rect(x,4,70,26),sim.Food.ToString(),19,Bone,false,true);T(new Rect(x,27,100,16),"FOOD LOADS",9,Brass,false,true);
        T(new Rect(side-178,5,163,40),Months[sim.data.month]+"  "+sim.data.year+" BC",16,Bone,true,false,TextAnchor.MiddleRight);
        Fill(new Rect(side,10,1,31),TealInk);
        if(B(new Rect(side+12,10,rail*.48f-12,31),"City ledger",true))Open("ledger");
        if(B(new Rect(side+rail*.48f+8,10,rail*.52f-20,31),"Menu",true))Open("menu");
    }
    void Open(string which){page=page==which?"":which;Play(CityCue.Inspect);startNewConfirm=false;if(page=="menu")RefreshSaveAvailability();}
    void Sidebar(float x){
        float w=rail;Fill(new Rect(x,52,w,screenH-52),Paper);Fill(new Rect(x,52,3,screenH-52),Brass);
        float left=x+15,inner=w-30;
        if(sim.Saga?.Flood==true) {
            var a=sim.Saga;
            Fill(new Rect(x+3,52,w-3,74),Ink);
            T(new Rect(left,59,inner,18),"ATLANTIS    /    VI",10,Brass,false,true);
            T(new Rect(left,77,inner,39),a.ended?"The Chronicle":"Evacuation",24,Bone,true);
            T(new Rect(left,144,inner,76),a.ended?"The last fleet has sailed.":a.failed?"The fleet failed to reach safety.":sim.WaveWarning,16,Ink,true,false,TextAnchor.UpperLeft,true);
            int rescueRow=0;
            foreach(var item in new[]{("Safe arrivals",a.rescued),("Required",sim.RescueTarget),("Aboard",a.aboard),("Reachable",sim.ReachableResidents),("Lost",a.lost)}) {
                float y=228+rescueRow++*33;
                Line(left,y,inner,Rule);
                T(new Rect(left,y,inner,32),item.Item1,15,Ink);
                T(new Rect(left,y,inner,32),item.Item2.ToString(),16,TealInk,false,true,TextAnchor.MiddleRight);
            }
            if(B(new Rect(left,416,inner,35),a.ended?"Read the ending":a.failed?"Review rescue":"Organize the fleet",true))Open("adventure");
            Atlas(left,inner);
            return;
        }
        if(page=="inspect"&&selectedCharacter!=null){CharacterPanel(left,inner,selectedCharacter);Atlas(left,inner);return;}
        if(page=="inspect"&&selected!=null){InspectPanel(left,inner);Atlas(left,inner);return;}
        Fill(new Rect(x+3,52,w-3,74),Ink);T(new Rect(left,59,inner,18),"CONSTRUCTION",10,Brass,false,true);
        T(new Rect(left,77,inner,39),groupHead[category],27,Bone,true);
        float tabW=(w-6)/5;
        for(int i=0;i<5;i++){
            var r=new Rect(x+3+i*tabW,126,tabW,35);Fill(r,i==category?TealInk:DeepInk);T(r,groups[i],11,i==category?Bright:Bone,false,i==category,TextAnchor.MiddleCenter);
            if(i==category)Fill(new Rect(r.x+7,r.yMax-3,r.width-14,2),Brass);
            if(Hit(r)){category=i;palettePage=0;tool="";selected=null;page="";Play(CityCue.Inspect);}
        }
        var all=sim.rules.Values.Where(b=>b.key!="clear"&&b.group==category&&sim.Available(b.key)).ToList();
        int pages=Mathf.Max(1,Mathf.CeilToInt(all.Count/8f));palettePage=Mathf.Clamp(palettePage,0,pages-1);
        var choices=all.Skip(8*palettePage).Take(8).ToList();float gap=6;float cw=(inner-gap)*.5f;
        float cardsTop=173;
        if(category==2){
            if(B(new Rect(left,cardsTop,inner,28),"Workforce  ·  "+(sim.Jobs-sim.Employed)+" vacant jobs"))Open("workforce");
            cardsTop+=35;
        }
        float maxCards=screenH-cardsTop+12-225-75-(pages>1?30:0);float row=Mathf.Clamp(maxCards/Mathf.Max(1,Mathf.Ceil(choices.Count*.5f)),55,87);
        for(int i=0;i<choices.Count;i++){
            var b=choices[i];float bx=left+(i%2)*(cw+gap),by=cardsTop+(i/2)*row;var r=new Rect(bx,by,cw,row-gap);
            bool chosen=tool==b.key;Fill(r,chosen?CityMesh.C("e1dfbb"):LightPaper);Edge(r,chosen?TealInk:Rule);
            if(chosen)Fill(new Rect(bx,by,3,r.height),TealInk);
            float artH=r.height-21;Texture(new Rect(bx+2,by+1,cw-4,artH),view.Icon(b.key));
            T(new Rect(bx+3,r.yMax-22,cw-6,20),b.label,Mathf.RoundToInt(cw<120?10.5f:12),Ink,false,true,TextAnchor.MiddleCenter);
            if(Hit(r))Choose(b.key);
        }
        float dy=cardsTop+Mathf.Ceil(choices.Count*.5f)*row+4;
        if(pages>1){if(B(new Rect(left,dy,49,23),"‹"))palettePage=(palettePage+pages-1)%pages;
            T(new Rect(left+52,dy,inner-104,23),(palettePage+1)+" / "+pages,11,Muted,false,true,TextAnchor.MiddleCenter);
            if(B(new Rect(left+inner-49,dy,49,23),"›"))palettePage=(palettePage+1)%pages;dy+=30;}
        var selectedRule=tool!=""?sim.rules[tool]:null;
        if(selectedRule!=null){
            Line(left,dy,inner,Rule);T(new Rect(left,dy+5,inner-55,26),selectedRule.label,19,Ink,true);
            T(new Rect(left+inner-64,dy+5,64,26),selectedRule.cost+" dr",14,TealInk,false,true,TextAnchor.MiddleRight);
            T(new Rect(left,dy+34,inner,44),tool=="clear"?"Click a building to remove it, or drag across several. Each highlighted site costs "+selectedRule.cost+" dr.":selectedRule.desc,12,Muted,false,false,TextAnchor.UpperLeft,true);
        }else T(new Rect(left,dy+5,inner,40),"Click a character or building to inspect it.",13,Muted,false,false,TextAnchor.UpperLeft,true);
        Atlas(left,inner);
    }
    void Atlas(float x,float w){
        float y=screenH-186;Line(x,y-6,w,Rule);
        T(new Rect(x,y,77,23),"Overview",17,Ink,true);
        T(new Rect(x+77,y,29,23),"N  ↑",11,Muted,false,true);
        if(sim.Saga?.Flood!=true && B(new Rect(x+w-107,y-2,107,26),"Clear Land",false,tool=="clear"))Choose("clear");
        var r=new Rect(x,y+27,w,108);Fill(r,Navy);
        GUI.DrawTexture(r,view.minimap,ScaleMode.StretchToFill);Edge(r,Brass);
        float nx=view.center.x/sim.land.width,nz=view.center.y/sim.land.depth;float vw=Mathf.Clamp(view.zoom/sim.land.width,.035f,.27f);
        Edge(new Rect(r.x+nx*r.width-r.width*vw/2,r.y+(1-nz)*r.height-r.height*vw/2,r.width*vw,r.height*vw),Color.white);
        if(Hit(r)){Vector2 p=Event.current.mousePosition;view.center=new Vector2((p.x-r.x)/r.width*sim.land.width,(1-(p.y-r.y)/r.height)*sim.land.depth);}
        if(B(new Rect(x,y+142,w*.5f-3,29),"−  Zoom out"))view.zoom=Mathf.Min(28,view.zoom+1.5f);
        if(B(new Rect(x+w*.5f+3,y+142,w*.5f-3,29),"+  Zoom in"))view.zoom=Mathf.Max(5,view.zoom-1.5f);
    }
    CampaignPlace mapFocus;
    void Locate(CampaignPlace place) {
        mapFocus=place;
        view.center=(Vector2Int)place.gate;
        page=""; tool="";
    }
    void DrawMapPlaces(float side) {
        var e=sim.Start.episode;
        if (e==null) return;
        foreach (var place in e.layout.places) {
            if (!(place.landmark || place==mapFocus)) continue;
            var gate=(Vector2Int)place.gate;
            var anchor=new Vector3(gate.x,sim.land.Y(gate.x,gate.y)+.52f,gate.y);
            Vector3 screen=cam.WorldToScreenPoint(anchor);
            float x=screen.x/scale, y=screenH-screen.y/scale;
            if (x<70 || x>side-76 || y<65 || y>screenH-52) continue;
            var rect=new Rect(x-64,y-22,128,22);
            Fill(rect,place==mapFocus?Ink:DeepInk); T(rect,place.name,12,Bone,true,false,TextAnchor.MiddleCenter);
            if (Hit(rect)) Locate(place);
        }
        if (mapFocus==null) return;
        var box=new Rect(15,146,253,90);
        Fill(box,Paper); Edge(box,Brass);
        T(new Rect(box.x+9,box.y+4,box.width-42,23),mapFocus.name,15,Ink,true);
        T(new Rect(box.x+9,box.y+28,box.width-18,58),mapFocus.id=="spring" ? (sim.QuarryBlocked ? "Send guards from the campaign panel to restore marble production." : "The spring is safe. Quarries can work again.") : sim.GoalName,13,Ink,false,false,TextAnchor.UpperLeft,true);
        if (B(new Rect(box.xMax-28,box.y+3,24,23),"×")) mapFocus=null;
    }
    void MapHud(float side){
        DrawMapPlaces(side);
        var r=new Rect(16,70,235,69);Fill(r,new Color(.96f,.93f,.81f,.96f));Edge(r,Rule);Fill(new Rect(r.x,r.y,4,r.height),Brass);
        T(new Rect(31,76,204,17),sim.Atlantean?"ATLANTEAN SETTLEMENT":sim.Start.episode!=null?"MYCENAEAN SETTLEMENT":"AEGEAN COAST",10,Muted,false,true);
        CoastalStandards(side);
        if(PlaceName.Length<14)Glyphs(31,99,PlaceName,.73f,244);else T(new Rect(31,92,207,41),PlaceName,20,Ink,true);
        if (sim.Saga!=null || sim.Start.episode != null || sim.Start.mode == "tutorial") {
            var goal = new Rect(16,screenH-111,265,67);
            Fill(goal,DeepInk);
            Edge(goal,Brass);
            if(sim.Saga!=null) {
                var a=sim.Saga;
                string note=a.Landing?"LANDING  ·  "+Math.Max(0,(sim.IslandLimit-a.elapsed)/30)+" s":a.Flood?"THE FALL  ·  "+a.rescued+" / "+sim.RescueTarget:"ATLANTIS  ·  "+a.Episode.title.ToUpperInvariant();
                T(new Rect(28,goal.y+4,238,18),note,11,Brass,false,true);
                T(new Rect(28,goal.y+24,240,38),sim.IslandBusy?"Voyage under way":sim.IslandObjective,15,Bone,true,false,TextAnchor.MiddleLeft,true);
            } else if (sim.Start.mode == "tutorial") DrawLessonStatus(goal);
            else {
                T(new Rect(28,goal.y+4,238,18),sim.data.run.lifecycle=="ending" ? "VICTORY AT TROY" : sim.Start.episode.landing ? "FLEET DEPARTS IN "+Math.Max(0,(sim.LandingLimit-sim.data.run.active.elapsed+29)/30)+" SECONDS" : "CURRENT OBJECTIVE",10,Brass,false,true);
                T(new Rect(28,goal.y+24,240,38),sim.GoalName,16,Bone,true,false,TextAnchor.MiddleLeft,true);
            }
            if (Hit(goal)) Open("adventure");
        }
        float by=screenH-31;Fill(new Rect(0,by,side,31),DeepInk);
        if(B(new Rect(5,by+3,69,25),paused?"Resume":"Pause",true))paused=!paused;
        if(B(new Rect(80,by+3,23,25),"−",true))ChangeSpeed(-10);T(new Rect(105,by,45,31),sim.data.speed+"%",12,Bone,false,true,TextAnchor.MiddleCenter);
        if(B(new Rect(151,by+3,23,25),"+",true))ChangeSpeed(10);
        string hint=sim.Saga?.Flood==true?"Open the campaign panel to review the fleet. Right-drag to pan.":noticeUntil>Time.realtimeSinceStartup?notice:tool=="road"||tool=="avenue"?"Drag to build   ·   Right-click to cancel or inspect a character   ·   Right-drag to pan":tool!=""?"Click to place   ·   R rotates   ·   Right-click to cancel or inspect a character":"Click a character or building to inspect   ·   Right-drag to pan   ·   Scroll to zoom";
        if(tool=="clear" && (clearHint!=null || noticeUntil<=Time.realtimeSinceStartup))
            hint=(clearHint??"Click a building or drag an area to clear")+"   ·   Right-click to cancel";
        T(new Rect(190,by,side-207,30),hint,12,Bone);
    }
    void CoastalStandards(float side){
        if(sim.Adventure?.id!="coastal-watch" || sim.data.episode!=2 || sim.ProgressRecord.raid=="repelled")return;
        var labels=new System.Collections.Generic.List<Rect>();
        void Marker(float x,float z,string name,Color color){
            var pos=cam.WorldToScreenPoint(new Vector3(x,sim.land.Y(Mathf.RoundToInt(x),Mathf.RoundToInt(z))+1.1f,z));
            var rect=new Rect(pos.x/scale-58,(Screen.height-pos.y)/scale-21,116,20);
            if(pos.z<=0 || rect.x<0 || rect.xMax>=side || rect.y<54 || rect.yMax>=screenH-35)return;
            while(labels.Exists(other=>other.Overlaps(rect)))rect.y-=21;
            labels.Add(rect);Fill(rect,DeepInk);Edge(rect,color);T(rect,name,11,Bone,false,true,TextAnchor.MiddleCenter);
        }
        var a=sim.Adventure;var target=a.layout.target;
        Marker(target.x,target.y,"Harbor target",Brass);
        if(sim.CoastalBattle)Marker(sim.data.invaderX,sim.data.invaderZ,a.hostile,CityMesh.C("dc765c"));
        foreach(var company in sim.data.companies.GroupBy(c=>c.affiliation).Select(g=>g.First())){
            bool ally=company.affiliation=="arcadian";
            Marker(company.x,company.z,ally?a.ally:a.local,ally?Brass:Bright);
        }
    }
    void CharacterPanel(float x,float w,CharacterFigure figure){
        T(new Rect(x,61,w-62,24),figure.design.group.ToUpperInvariant(),11,Muted,false,true);
        if(B(new Rect(x+w-50,61,50,25),"Close")){ClosePanel();return;}
        T(new Rect(x,88,w,32),figure.design.name,22,Ink,true);
        var frame=new Rect(x,127,w,128);
        Fill(frame,CityMesh.C("e4dbc2"));
        if(Event.current.type==EventType.Repaint)
            Texture(frame,view.ShowCharacter(figure.design,figure.Action,153,anim,figure));
        Edge(frame,Rule);
        float y=265;
        void Detail(string label,string value,bool wrap=false){
            T(new Rect(x,y,w,18),label,12,Muted);
            float height=wrap?46:25;
            T(new Rect(x,y+17,w,height),value,16,Ink,false,true,wrap?TextAnchor.UpperLeft:TextAnchor.MiddleLeft,wrap);
            y+=height+20;Line(x,y,w,Rule);y+=7;
        }
        Detail("Current action",figure.Activity,true);
        if(figure.site!=null){
            var site=figure.site;
            T(new Rect(x,y,w,18),"From",12,Muted);
            var location=new Rect(x,y+20,w,30);
            bool enabled=GUI.enabled;
            GUI.enabled=enabled && sim.At(site.x,site.z)==site;
            if(B(location,site.rule.label+"  ("+site.x+", "+site.z+")"))view.center=site.Center;
            GUI.enabled=enabled;
            y=location.yMax+7;
        }
        if(figure.formationSlot>=0){
            string unit=figure.company==null?"Invaders":"Company "+(figure.company.id+1);
            if(sim.Adventure!=null)unit=figure.company==null?sim.Adventure.hostile:figure.company.affiliation=="arcadian"?sim.Adventure.ally:sim.Adventure.local;
            Detail("Formation",unit+"  ·  Soldier "+(figure.formationSlot+1));
        }
    }
    void InspectPanel(float x,float w){
        var s=selected;T(new Rect(x,61,w-52,32),s.rule.label,22,Ink,true);if(B(new Rect(x+w-50,65,50,25),"Close")){page="";selected=null;return;}
        bool guided = s == guideSelection;
        if (guided && B(new Rect(x,99,w,27),"Back to guide")) { page="guide"; return; }
        Texture(new Rect(x+10,guided ? 129 : 109,w-20,guided ? 81 : 101),view.Icon(s.key, s.awaitingHousehold ? -1 : s.level));
        T(new Rect(x,217,w,42),s.awaitingHousehold ? sim.PlotStatus(s) : s.rule.desc,13,Muted,false,false,TextAnchor.UpperLeft,true);
        float y=270;void Row(string a,string b){T(new Rect(x,y,w*.60f,25),a,13,Muted);T(new Rect(x+w*.55f,y,w*.45f,25),b,14,Ink,false,true,TextAnchor.MiddleRight);Line(x,y+26,w,Rule);y+=31;}
        Row("Road access",s.net>=0?"Connected":"Disconnected");
        if(s.rule.jobs>0||CitySimulation.JobsNeeded(s)>0)Row("Workers",s.workers+" / "+CitySimulation.JobsNeeded(s));
        if(sim.Adventure!=null){
            var delivery=sim.DeliveryAt(s);
            if(delivery!=null){
                T(new Rect(x,y,w,50),delivery.Description,13,Ink,false,false,TextAnchor.UpperLeft,true);y+=52;
                if(sim.At(delivery.shelf.x,delivery.shelf.z)==delivery.shelf && B(new Rect(x,y,w,27),"Locate storage")){
                    view.center=delivery.shelf.Center;Inspect(new Vector2Int(delivery.shelf.x,delivery.shelf.z));
                }
                y+=32;
            }
            if(s.key=="armor" && s.workers>0 && !sim.HasBronze(s)){T(new Rect(x,y,w,36),"Waiting for bronze on this road network.",13,Ink,false,false,TextAnchor.UpperLeft,true);y+=40;}
        }
        if(CitySimulation.IsStorage(s))StorageOrders(s,x,y,w);
        if(s.key=="wharf"){
            if(B(new Rect(x,y,w,30),s.crewOffDuty?"Recall the crew":"Send the crew home"))sim.SetWharfCrew(s,s.crewOffDuty);
            y+=35;
        }
        if(s.key=="house"||s.key=="elite"){
            var rank=sim.housing[s.key=="house"?s.level:6+s.level];
            Row("Dwelling",s.awaitingHousehold?"Housing plot":s.key=="elite"&&s.level==0?"Vacant":rank.label);
            if(sim.BargainDue)Row("Displaced residents",s.displaced.ToString());
            Row("Residents",s.people+" / "+(s.key=="elite"&&s.level==0?0:rank.capacity));
            Row("Water / Food",(s.water>0?"Yes":"No")+" / "+(s.food>0?"Yes":"No"));
            Row("Fleece / Olive oil",(s.fleece>0?"Yes":"No")+" / "+(s.oil>0?"Yes":"No"));
            Row("Culture",s.CulturalServices+" types · "+s.culture);
            Row("Health",s.health+" / 100");
        }
        if(s.key=="market"){foreach(var pair in new[]{("Food",1),("Fleece",2),("Olive oil",4)}){bool exists=(s.vendors&pair.Item2)!=0;if(B(new Rect(x,y,w,29),pair.Item1+(exists?" vendor open":" vendor  ·  "+sim.VendorCost+" dr"))&&!exists){if(!sim.InstallVendor(s,pair.Item2))Say("Insufficient drachmas.");}y+=34;}}
        if(s.key=="trade"&&B(new Rect(x,y,w,30),"Open trade ledger"))page="trade";
        if(CitySimulation.IsSanctuary(s.key)) {
            int i=CitySimulation.God(s.key);
            T(new Rect(x,y,w,54),CitySimulation.Powers[i],13,Ink,false,false,TextAnchor.UpperLeft,true);y+=58;
            if(B(new Rect(x,y,w,30),sim.PrayerLabel(s))){sim.Pray(s);Say(sim.News);}
            if(sim.Saga!=null && B(new Rect(x,y+34,w,30),"Worship and vows")){godIndex=i;page="pantheon";}
        }
        if(CitySimulation.MonumentKey(s.key) && B(new Rect(x,y,w,30),"Deliver materials  ·  "+(int)s.progress+"/3"))
            Say(sim.DeliverStone(s)?"Materials delivered.":"Needs staff and timber for a hippodrome or marble for a temple or pyramid.");
        if(s.key=="palace"&&B(new Rect(x,y,w,30),"Muster defenders")){sim.Muster();Say(sim.News);companyMask=sim.data.companies.Count>0?1:0;page="";tool="";}
        if(s.key=="palace"&&sim.data.companies.Count>0&&B(new Rect(x,y+35,w,30),"Send companies home")){sim.Order(-1,new Vector2Int(s.x,s.z),true);Say(sim.News);}
    }
    void Modal(){
        float top = atTitle ? 0 : 52;
        Fill(new Rect(0,top,screenW,screenH-top),new Color(.04f,.10f,.11f,.5f));float w=page=="characters"?740:page=="history"||page=="places"||page=="new"||page=="world"||page=="diplomacy"||page=="adventure"?725:page=="ledger"||page=="trade"||page=="workforce"?596:420;
        float h=page=="characters"?552:page=="menu"?443:page=="history"||page=="places"?540:page=="new"?490:page=="world"||page=="diplomacy"||page=="adventure"||page=="workforce"?578:page=="ledger"||page=="trade"?510:page=="settings"?410:378;
        if(page=="voyages" || page=="cities" || page=="pantheon" || page=="chronicle" || page=="refuge" || page=="adventure" && sim.Saga!=null){w=760;h=604;}
        if(page=="guide"){w=810;h=575;}
        Rect box=new Rect((screenW-w)/2,(screenH-h)/2,w,h);Fill(box,Paper);Edge(box,Brass);float x=box.x+23,y=box.y+16,inside=w-46;
        string title=page=="characters"?"Characters":page=="new"?"Found a New City":page=="menu"?"City menu":page=="ledger"?"City ledger":page=="trade"?"Trade ledger":page=="adventure"?(sim.Start.mode=="tutorial"?"Tutorial guide":"Adventure ledger"):page=="world"?"Aegean Sea":page=="diplomacy"?sim.NameOf(diplomaticCity):page=="help"?"Governor’s guide":page=="workforce"?"Workforce":"Settings";
        if(page=="history")title="Campaign chronicle";else if(page=="places")title="Find a place";else if(page=="quit")title="Leave the city";else if(page=="load")title="Load saved city";else if(page=="saveError")title="Couldn’t save city";
        if(page=="guide")title="Kallipolis guide";
        if(page=="voyages")title="Routes of Atlantis";
        if(page=="cities")title="Saved cities";
        if(page=="pantheon")title="Pantheon";
        if(page=="chronicle")title="The Atlantean Chronicle";
        if(page=="refuge")title="Found a new homeland";
        if(page=="adventure" && sim.Saga!=null)title=AtlantisBook.Current.campaigns[sim.Saga.era];
        T(new Rect(x,y,inside-68,42),title,29,Ink,true);if(B(new Rect(box.xMax-85,y+6,62,27),"Close")){ClosePanel();return;}
        y+=51;Line(x,y,inside,Rule);y+=13;
        if(page=="guide")KallipolisGuide(x,y,inside);
        else if(page=="voyages")IslandChart(x,y,inside);
        else if(page=="cities")CityList(x,y,inside);
        else if(page=="pantheon")PantheonPanel(x,y,inside);
        else if(page=="chronicle")IslandHistory(x,y,inside);
        else if(page=="refuge")RefugePanel(x,y,inside);
        else if(page=="adventure" && sim.Saga!=null)IslandPanel(x,y,inside);
        else if(page=="quit"||page=="load"||page=="saveError"){FilePanel(x,y,inside);
        }else if(page=="menu"){
            foreach(var entry in new[]{("Resume city",""),("Save city","save"),("Load saved city","load"),("Found a city","new"),("Characters","characters"),("Settings","settings"),("Governor’s guide","help"),("Quit game","quit")}){
                GUI.enabled=entry.Item2!="load"||hasSave;
                if(B(new Rect(x,y,inside,31),entry.Item1)){
                    switch(entry.Item2){case "new":OpenFounding();break;case "save":SaveGame();break;case "load":RequestLoad();break;default:page=entry.Item2;fileMessage="";break;}
                }
                GUI.enabled=true;y+=38;
            }
        }else if(page=="characters"){CharacterGallery(x,y,inside);
        }else if(page=="settings"){
            T(new Rect(x,y,inside,28),"Display",18,Ink,true);y+=33;
            if(B(new Rect(x,y,inside,29),Screen.fullScreen?"Use windowed display":"Use full screen"))Screen.fullScreen=!Screen.fullScreen;y+=36;
            foreach(var width in new[]{1280,1920,2560}){float bw=(inside-12)/3;int n=Array.IndexOf(new[]{1280,1920,2560},width);if(B(new Rect(x+n*(bw+6),y,bw,28),width+" × "+width*9/16))Screen.SetResolution(width,width*9/16,Screen.fullScreenMode);}y+=36;
            T(new Rect(x,y,inside,25),"Frame rate",16,Ink,true);y+=30;
            int i=0;foreach(int rate in new[]{60,120,144,-1}){float bw=(inside-15)/4;if(B(new Rect(x+i*(bw+5),y,bw,29),rate<0?"Uncapped":rate+" fps",false,Application.targetFrameRate==rate)){Application.targetFrameRate=rate;PlayerPrefs.SetInt("frameRate",rate);}i++;}y+=45;
            T(new Rect(x,y,inside,25),"Sound",18,Ink,true);y+=32;if(B(new Rect(x,y,102,28),muted?"Unmute":"Mute")){muted=!muted;PlayerPrefs.SetInt("muted",muted?1:0);}
            float newVolume=GUI.HorizontalSlider(new Rect(x+120,y+9,inside-120,18),volume,0,1);
            if(newVolume!=volume){volume=newVolume;PlayerPrefs.SetFloat("volume",volume);}
        }else if(page=="help"){
            foreach(var entry in new[]{("Build","Choose a card, then click clear ground. Drag roads. Right-click to put down a tool."),("Connect","Roads bring residents to housing and connect producers with markets and storage."),("Supply","Place farms on meadow, add a granary and install a food vendor at the agora."),("Look around","Right-drag, arrow keys or WASD to pan. Scroll to zoom. Space pauses. [ and ] change speed.")}){T(new Rect(x,y,inside,22),entry.Item1,16,Ink,true);T(new Rect(x,y+23,inside,43),entry.Item2,13,Muted,false,false,TextAnchor.UpperLeft,true);y+=68;}
        }else if(page=="new"){NewPanel(new Rect(x,y,inside,box.yMax-22-y));}
        else if(page=="trade"){
            TradePanel(x,y,inside);
        }else if(page=="workforce"){WorkforcePanel(x,y,inside);}
        else if(page=="adventure"){AdventurePanel(x,y,inside);}
        else if(page=="history"){HistoryPanel(x,y,inside);}
        else if(page=="places"){
            var places=sim.Start.layout.places;
            for(int i=0;i<places.Length;i++){
                var p=places[i];
                if(B(new Rect(x+(i%2)*inside*.5f,y+(i/2)*29,inside*.5f-4,26),p.name)) Locate(p);
            }
        }
        else if(page=="diplomacy"){DiplomacyPanel(x,y,inside);}
        else if(page=="world"){WorldPanel(x,y,inside);
        }else if(page=="ledger"){
            T(new Rect(x,y,inside,32),PlaceName,23,Ink,true);y+=39;
            foreach(var pair in new[]{("Settlement goal",sim.GoalName),("Residents",sim.Population.ToString("N0")),("Filled jobs",sim.Employed+" of "+sim.Jobs),("Treasury",sim.data.coins.ToString("N0")+" drachmas"),("Tax policy",CitySimulation.TaxLabels[sim.data.tax]+"  ·  "+CitySimulation.TaxRates[sim.data.tax]+"%"),("Defense",sim.data.raiders>0?"Under attack":"At peace")}){T(new Rect(x,y,inside*.4f,26),pair.Item1,14,Muted);T(new Rect(x+inside*.4f,y,inside*.6f,26),pair.Item2,15,Ink,false,true,TextAnchor.MiddleRight);Line(x,y+26,inside,Rule);y+=30;}
            if(B(new Rect(x,y+2,inside*.48f,29),"Lower taxes"))sim.data.tax=Mathf.Max(0,sim.data.tax-1);if(B(new Rect(x+inside*.52f,y+2,inside*.48f,29),"Raise taxes"))sim.data.tax=Mathf.Min(6,sim.data.tax+1);y+=40;
            if(B(new Rect(x,y,inside*.48f,30),"Open trade ledger"))page="trade";
            if(B(new Rect(x+inside*.52f,y,inside*.48f,30),"Manage workforce"))page="workforce";y+=36;
            if(sim.Saga!=null) {
                if(B(new Rect(x,y,inside*.48f,29),"Campaign"))page="adventure";
                if(B(new Rect(x+inside*.52f,y,inside*.48f,29),"Pantheon"))page="pantheon";
                y+=34;
            }
            if (sim.Start.episode!=null || sim.Start.mode=="tutorial") {
                if(B(new Rect(x,y,inside*.48f,29),sim.Start.mode=="tutorial"?"Tutorial guide":"Adventure objectives"))page="adventure";
                if(sim.Start.episode!=null && B(new Rect(x+inside*.52f,y,inside*.48f,29),"Aegean map")) { regionSelection=""; page="world"; }
                y+=34;
            }
            if (sim.Start.id=="kallipolis") {
                if (B(new Rect(x,y,inside,31),"Kallipolis guide",true)) page="guide";
                y+=35;
            }
            T(new Rect(x,y,inside,49),sim.News,13,Muted,false,false,TextAnchor.MiddleLeft,true);
        }
    }
    void WorkforcePanel(float x,float y,float w){
        T(new Rect(x,y,w,29),sim.Employed+" employed    ·    "+(sim.Workforce-sim.Employed)+" unemployed    ·    "+(sim.Jobs-sim.Employed)+" vacant jobs",17,Ink,false,true);
        y+=39;
        T(new Rect(x,y,w*.53f,28),"Wages",18,Ink,true);
        int wage=sim.data.wageAdjustment;
        int adjusted=StepControl(new Rect(x+w*.57f,y,w*.43f,28),wage+2,CitySimulation.WageNames);
        if(adjusted!=wage+2)sim.SetWages(adjusted-2);
        y+=35;
        T(new Rect(x,y,w*.55f,24),"Monthly payroll at current staffing",14,Muted);
        T(new Rect(x+w*.55f,y,w*.45f,24),sim.MonthlyPayroll+" drachmas",14,Ink,false,true,TextAnchor.MiddleRight);
        y+=37;
        T(new Rect(x,y,w*.47f,22),"Sector",14,Muted,false,true);
        T(new Rect(x+w*.45f,y,w*.24f,22),"Filled / needed",14,Muted,false,true,TextAnchor.MiddleCenter);
        T(new Rect(x+w*.70f,y,w*.30f,22),"Hiring priority",14,Muted,false,true,TextAnchor.MiddleCenter);
        y+=26;
        for(int i=0;i<CitySimulation.SectorNames.Length;i++){
            Line(x,y,w,Rule);
            T(new Rect(x,y,w*.45f,32),CitySimulation.SectorNames[i],15,Ink);
            T(new Rect(x+w*.45f,y,w*.24f,32),sim.sectorWorkers[i]+" / "+sim.sectorJobs[i],15,Ink,false,false,TextAnchor.MiddleCenter);
            int current=sim.data.laborPriorities[i];
            int priority=StepControl(new Rect(x+w*.70f,y+3,w*.30f,26),current,CitySimulation.PriorityNames);
            if(priority!=current)sim.SetLaborPriority((CitySimulation.Sector)i,priority);
            y+=34;
        }
        y+=7;
        T(new Rect(x,y,w,30),"In a shortage, higher-priority sectors hire first. Higher wages attract more workers.",13,Muted,false,false,TextAnchor.MiddleLeft,true);
        if(B(new Rect(x,y+38,141,29),"City ledger"))page="ledger";
    }
    int StepControl(Rect r,int value,string[] labels){
        const float button=30;
        if(value>0&&B(new Rect(r.x,r.y,button,r.height),"−"))return value-1;
        T(new Rect(r.x+button,r.y,r.width-2*button,r.height),labels[value],14,Ink,false,true,TextAnchor.MiddleCenter);
        if(value<labels.Length-1&&B(new Rect(r.xMax-button,r.y,button,r.height),"+"))return value+1;
        return value;
    }
    string foundingStep, previewCampaign;
    void OpenFounding() {
        foundingStep="modes";
        previewCampaign="";foundingName="";
        difficulty=atTitle ? "Normal" : sim.data.difficulty;
        startNewConfirm=false;
        page="new";
    }

    void SelectCampaign(string id) {
        foundingCampaign=id;
        foundingStep="free-preview";
        startNewConfirm=false;
    }

    SequenceRun browsedRun;
    string LockReason(SequenceCampaign story) {
        if (string.IsNullOrEmpty(story.preceding)) return "";
        var previous = CampaignCatalogue.Current.Campaign(story.preceding);
        return browsedRun?.outcomes.Any(o => o.episodeId == previous.episodes.Last()) == true ? "" : "Complete " + previous.title + " first.";
    }

    void NewPanel(Rect area) {
        var catalogue=CampaignCatalogue.Current;
        var sequence=catalogue.sequence;
        float x=area.x, y=area.y, w=area.width;
        bool Button(string label,bool primary=false) {
            bool pressed=B(new Rect(x,y,w,34),label,primary);
            y+=41;
            return pressed;
        }
        void Text(string message,float h,int size=15) {
            T(new Rect(x,y,w,h),message,size,Ink,size>18,false,TextAnchor.UpperLeft,true);
            y+=h+5;
        }
        void Back(string dest) {
            if (B(new Rect(x,area.yMax-36,115,32),"Back")) { foundingStep=dest; startNewConfirm=false; }
        }
        if (foundingStep=="modes") {
            if (Button("Campaigns",true)) foundingStep="civilizations";
            if (Button("Free Play")) foundingStep="free";
            return;
        }
        if (foundingStep=="civilizations") {
            Text("Choose a civilization",35,21);
            if (Button(sequence.name,true)) {
                browsedRun=SavedCampaignOverview();
                foundingStep="campaigns";
            }
            Text(sequence.premise,60);
            if(Button("Atlantis",true))foundingStep="atlantis";
            Text("Six eras, one capital. Honor the gods, sail west and carry your people through the last flood.",62);
            Back("modes"); return;
        }
        if(foundingStep=="atlantis") {
            Text("Atlantis    ·    Six campaigns",38,22);
            foreach(var name in AtlantisBook.Current.campaigns)Text(name,20);
            IslandDifficultyPicker(x,y,w);
            y+=42;
            NameField(x,y,w,"Atlantis");
            y+=39;
            if(Button("Found Atlantis",true))FoundNamed(CitySimulation.BeginAtlantis(difficulty),foundingName);
            Back("civilizations");return;
        }
        if (foundingStep=="free") {
            foreach (var start in catalogue.starts.Where(s => s.mode=="open" || s.mode=="town"))
                if (Button(start.title)) SelectCampaign(start.id);
            Back("modes"); return;
        }
        if (foundingStep=="campaigns") {
            Text(sequence.name + "  ·  Seven chapters",32,21);
            foreach (var story in catalogue.campaigns) {
                string status = LockReason(story).Length>0 ? "Locked" : story.order==1 ? "New campaign" : "Resume";
                if (Button(story.order+"   "+story.title+"    ·    "+status)) {
                    previewCampaign=story.id;
                    foundingStep="preview";
                }
            }
            Back("civilizations"); return;
        }
        bool campaign=foundingStep=="preview";
        SequenceCampaign chapter=campaign ? catalogue.Campaign(previewCampaign) : null;
        var episode=campaign ? catalogue.Episode(chapter.episodes[0]) : null;
        var selected=catalogue.Start(campaign ? sequence.startId : foundingCampaign);
        Text(campaign ? episode.title : selected.title,32,23);
        if (campaign) Text(episode.period+"   ·   "+chapter.ruler,22);
        Text(campaign ? episode.briefing : selected.preview,64);
        if (campaign) Text(chapter.challenge,45);
        string reason=campaign ? LockReason(chapter) : "";
        if (reason.Length>0) Text(reason,28);
        else if (!campaign || chapter.order==1) {
            float width=(w-24)/selected.difficulties.Length;
            for (int i=0;i<selected.difficulties.Length;i++) {
                string level=selected.difficulties[i];
                if (B(new Rect(x+i*(width+6),y,width,32),level=="VeryEasy"?"Very easy":level,false,level==difficulty)) {
                    difficulty=level; startNewConfirm=false;
                }
            }
            y+=43;
        }
        // Later campaigns open only from the preceding result, preserving the run's difficulty and cargo.
        bool continueRun=campaign && chapter.order>1;
        if (continueRun && reason.Length==0) Text("Load your saved campaign to resume earned progress.",36);
        bool enabled=GUI.enabled;
        GUI.enabled=enabled && reason.Length==0 && (!continueRun || hasSave);
        if(!continueRun){NameField(x,y,w,campaign?sequence.name:selected.title);y+=38;}
        string label=continueRun && reason.Length==0 ? "Load saved campaign" :
            startNewConfirm ? "Start in a new slot" : campaign ? "Start episode" : "Found City";
        if (Button(label,true)) {
            if (continueRun) ChooseSave();
            else if (!startNewConfirm && (!atTitle || campaign && hasSave)) startNewConfirm=true;
            else if (campaign) {
                FoundNamed(catalogue.OpenEpisode(episode.id,difficulty),foundingName);
            } else FoundNamed(new CitySimulation(selected.NewCity(difficulty),true),foundingName);
        }
        GUI.enabled=enabled;
        Back(campaign ? "campaigns" : "free");
    }
}
