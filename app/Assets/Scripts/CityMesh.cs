using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Flat faces on architecture, faceted vegetation and softly varied stone paving.
public partial class CityMesh {
    readonly List<Vector3> verts=new List<Vector3>(), normals=new List<Vector3>();
    readonly List<Color32> colors=new List<Color32>();readonly List<int> indices=new List<int>();
    public static Color C(string hex){ColorUtility.TryParseHtmlString("#"+hex,out var c);return c;}
    public static readonly Color Marble=C("eadfc2"),Sand=C("cab488"),Cream=C("f4eacb"),Rock=C("928e76"),Wood=C("785744"),Dark=C("484e49"),Roof=C("b65b3a"),Tile=C("d27c50"),Green=C("516e4c"),Leaf=C("82945d"),Bronze=C("a47c44"),Blue=C("527f9b"),Teal=C("327b80"),Wine=C("9f4f43"),Gold=C("dfb763");
    public Vector3 origin;public float scale=1, angle;
    Vector3 V(Vector3 p){p*=scale;if(angle!=0)p=Quaternion.Euler(0,angle,0)*p;return p+origin;}
    public void Face(Vector3 a,Vector3 b,Vector3 c,Color col,Vector3? d=null) {
        a=V(a);b=V(b);c=V(c);var normal=Vector3.Cross(b-a,c-a).normalized;int j=verts.Count;
        verts.Add(a);verts.Add(b);verts.Add(c);for(int i=0;i<3;i++){normals.Add(normal);colors.Add(col);}
        indices.Add(j);indices.Add(j+1);indices.Add(j+2);
        if(d.HasValue){verts.Add(V(d.Value));normals.Add(normal);colors.Add(col);indices.Add(j);indices.Add(j+2);indices.Add(j+3);}
    }
    public void Box(float x,float y,float z,float w,float h,float l,Color c){
        float X=x+w/2,L=x-w/2,N=z+l/2,S=z-l/2,T=y+h;
        var a=new Vector3(L,y,S);var b=new Vector3(X,y,S);var f=new Vector3(X,y,N);var e=new Vector3(L,y,N);
        var u=Vector3.up*h;Face(a,a+u,b+u,c,b);Face(b,b+u,f+u,c,f);Face(f,f+u,e+u,c,e);Face(e,e+u,a+u,c,a);Face(a+u,e+u,f+u,c,b+u);
    }
    public void Ring(float x,float y,float z,float r1,float r2,float height,Color c,int n=10,float spread=1,float offset=0){
        var top=new Vector3(x,y+height,z);for(int i=0;i<n;i++){
            float a=offset+i*Mathf.PI*2/n,b=offset+(i+1)*Mathf.PI*2/n;
            var u=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a)*spread);var v=new Vector3(Mathf.Cos(b),0,Mathf.Sin(b)*spread);
            var p=new Vector3(x,y,z);Color shade=c*(1+.055f*Mathf.Sin(i*2.2f));shade.a=1;
            Face(p+u*r1,top+u*r2,top+v*r2,shade,p+v*r1);
            if(r2>0)Face(top,top+v*r2,top+u*r2,c);
        }
    }
    public void Stone(float x,float y,float z,float r,float h,Color c,int seed){
        float n=CityLand.Hash(seed,15);Ring(x,y,z,r*.77f,r,h*.35f,c,7,.81f,n*4);Ring(x,y+h*.35f,z,r,r*.65f,h*.47f,c,7,.81f,n*4);Ring(x,y+h*.82f,z,r*.65f,r*.17f,h*.18f,c*1.04f,7,.81f,n*4);
    }
    void Oval(float x,float y,float z,float w,float d,Color color){
        var mid=new Vector3(x,y,z);for(int i=0;i<12;i++){float a=i*Mathf.PI/6,b=(i+1)*Mathf.PI/6;Face(mid,mid+new Vector3(Mathf.Sin(a)*w,0,Mathf.Cos(a)*d),mid+new Vector3(Mathf.Sin(b)*w,0,Mathf.Cos(b)*d),color);}
    }
    public void Tree(float x,float y,float z,float h,bool tall,int seed){
        Oval(x+h*.12f,y+.012f,z+h*.08f,h*(tall?.24f:.41f),h*.19f,C("81865d"));
        Ring(x,y,z,h*.075f,h*.047f,h*.55f,Wood,6);
        if(tall){var c=Color.Lerp(C("285448"),C("486949"),CityLand.Hash(seed,3));
            Ring(x,y+h*.18f,z,h*.055f,h*.16f,h*.25f,c,8,.82f);
            Ring(x,y+h*.43f,z,h*.16f,h*.09f,h*.36f,c*1.04f,8,.82f);
            Ring(x,y+h*.79f,z,h*.09f,0,h*.25f,c*1.1f,8,.82f);
        }else{
            for(int k=0;k<5;k++){float a=k*2.4f+seed;float j=k==4?0:h*.2f;
                Stone(x+Mathf.Cos(a)*j,y+h*(k==4?.64f:.4f),z+Mathf.Sin(a)*j,h*(k==4?.27f:.31f),h*.42f,Color.Lerp(Green,Leaf,CityLand.Hash(seed,k)),seed+k);}
        }
    }
    void Gable(float x,float y,float z,float w,float d,float rise,Color tile,bool ridges=true){
        float X=w/2,Z=d/2;
        var a=new Vector3(x-X,y,z-Z);var b=new Vector3(x+X,y,z-Z);var c=new Vector3(x+X,y,z+Z);var e=new Vector3(x-X,y,z+Z);
        var f=new Vector3(x,y+rise,z-Z);var g=new Vector3(x,y+rise,z+Z);
        Face(a,f,b,Marble);Face(e,c,g,Marble);Face(a,e,g,tile,f);Face(f,g,c,tile*.96f,b);
        if(!ridges)return;
        Box(x,y+rise-.018f,z,.067f,.048f,d+.035f,Tile);
        for(float s=-X+.11f;s<X;s+=.15f){
            float h=rise*(1-Mathf.Abs(s)/X);
            Box(x+s,y+h+.002f,z,.025f,.019f,d+.022f,Color.Lerp(tile,Tile,.48f));
        }
    }
    void Column(float x,float y,float z,float r,float h){
        Box(x,y,z,r*2.5f,.095f,r*2.5f,Sand);Ring(x,y+.09f,z,r,r*.78f,h-.19f,Marble,12);
        Ring(x,y+h-.15f,z,r*.81f,r*1.19f,.09f,Cream,12);Box(x,y+h-.06f,z,r*2.55f,.065f,r*2.55f,Marble);
    }
    void Front(float x,float y,float z,float w,float h,float d,Color c,int windows){
        Box(x,y,z,w,h,d,c);var front=z-d/2-.014f;
        Box(x,y,front,.24f,h*.7f,.032f,Dark);Box(x,y+h*.69f,front,.32f,.06f,.07f,Sand);
        Box(x-.133f,y,front-.018f,.036f,h*.69f,.054f,Sand);Box(x+.133f,y,front-.018f,.036f,h*.69f,.054f,Sand);
        Box(x,y+.015f,front-.075f,.38f,.055f,.16f,Marble);
        Box(x,y+h*.12f,z,w+.035f,.05f,d+.035f,Sand);
        for(int k=0;k<windows;k++){float dx=(k+.5f)/windows*w-w/2;if(Mathf.Abs(dx)<.21f)continue;
            Box(x+dx,y+h*.51f,front,.16f,.23f,.035f,Dark);Box(x+dx,y+h*.49f,front-.015f,.23f,.04f,.052f,Sand);Box(x+dx-.113f,y+h*.51f,front,.037f,.23f,.042f,Blue);}
        for(float dz=-d*.31f;dz<d*.5f;dz+=.48f)Box(x+w*.5f+.012f,y+h*.48f,z+dz,.028f,.23f,.15f,Blue*.65f);
        Box(x,y+h-.07f,z,w+.09f,.08f,d+.08f,Cream);
    }
    void Villa(float x,float z,float w,float d,float h,int variant){
        var stucco=Color.Lerp(Marble,new Color(.9f,.79f,.61f),CityLand.Hash(variant,3)*.52f);
        Front(x,.09f,z,w,h,d,stucco,4);
        Gable(x,.09f+h,z,w+.16f,d+.17f,.24f+w*.11f,Color.Lerp(Roof,Tile,CityLand.Hash(variant,5)));
    }
    void Temple(float w,float d,bool palace){
        float bw=w*.79f,bd=d*.81f;float y=.12f;
        for(int i=0;i<4;i++){Box(0,y,0,bw+.51f-i*.135f,.115f,bd+.51f-i*.135f,Color.Lerp(Sand,Marble,i*.33f));y+=.115f;}
        float h=palace?1.5f:1.85f;
        Front(0,y,.02f,bw*.56f,h*.94f,bd*.72f,Marble,5);
        var nx=palace?5:6;for(int side=-1;side<=1;side+=2){
            for(int i=0;i<nx;i++)Column(Mathf.Lerp(-bw*.45f,bw*.45f,i/(float)(nx-1)),y,side*bd*.45f,.115f,h);
            for(int j=1;j<6;j++)Column(side*bw*.45f,y,Mathf.Lerp(-bd*.45f,bd*.45f,j/6f),.115f,h);}
        Box(0,y+h,0,bw,.16f,bd,Marble);Box(0,y+h+.14f,0,bw+.14f,.14f,bd+.18f,Cream);
        for(int side=-1;side<=1;side+=2)for(int i=0;i<19;i++)Box(Mathf.Lerp(-bw/2+.08f,bw/2-.08f,i/18f),y+h+.146f,side*(bd*.5f+.099f),.075f,.1f,.035f,Blue);
        Gable(0,y+h+.29f,0,bw+.32f,bd+.36f,bw*.21f,Roof);
        for(int side=-1;side<=1;side+=2){float z=side*(bd+.37f)/2;
            for(int k=-2;k<=2;k++)Ring(k*.31f,y+h+.32f,z,.12f,.07f,.2f-Mathf.Abs(k)*.03f,Sand,7);
            Ring(0,y+h+.29f+bw*.21f,z,.095f,.03f,.15f,Bronze);}
    }
    void Stall(float x,float z,float width,Color shade){
        for(int i=-1;i<=1;i+=2)for(int j=-1;j<=1;j+=2)Box(x+i*width*.44f,.09f,z+j*.25f,.065f,.7f,.065f,Wood);
        Box(x,.16f,z,width*.86f,.27f,.43f,Wood);
        for(int j=0;j<5;j++){Color c=j%2==0?shade:Cream;Box(x-width/2+(j+.5f)*width/5,.75f,z,width/5+.008f,.065f,.72f,c);Box(x-width/2+(j+.5f)*width/5,.64f,z-.34f,width/5+.008f,.14f,.04f,c);}
        for(int j=0;j<5;j++)Stone(x+(j-2)*width*.13f,.43f,z-.1f,.084f,.1f,j%2==0?Gold:Wine,j);
    }
    void FishingWharf(){
        Color plank=C("ad8256"), rope=C("d3ae75");
        // Leave the front of the lot open as a slipway for the skiff.
        for(int i=0;i<8;i++)
            Box(0,.12f,-.21f+i*.15f,1.88f,.10f,.144f,Color.Lerp(Wood,plank,.55f+.12f*(i%3)));
        foreach(float x in new[]{-.84f,.84f})
            foreach(float z in new[]{-.23f,.80f})
                Ring(x,0,z,.075f,.063f,.33f,Wood,8);
        foreach(float x in new[]{-.48f,.43f})
            Box(x,.02f,-.63f,.12f,.07f,.63f,Wood);
        WharfSkiff();

        // A sloping linen awning shades the catch on the rear half of the deck.
        foreach(float x in new[]{-.83f,.22f}){
            Box(x,.22f,-.14f,.065f,.80f,.065f,Wood);
            Box(x,.22f,.78f,.065f,.99f,.065f,Wood);
        }
        Box(-.305f,.98f,-.14f,1.18f,.06f,.06f,Wood);
        Box(-.305f,1.17f,.78f,1.18f,.06f,.06f,Wood);
        for(int i=0;i<5;i++){
            float left=-.95f+i*.26f,right=left+.26f;
            Color cloth=i%2==0?Teal:Cream;
            Vector3 a=new Vector3(left,1.02f,-.24f), b=new Vector3(right,1.02f,-.24f);
            Vector3 mid=new Vector3(left,1.035f,.25f), back=new Vector3(left,1.24f,.88f);
            Vector3 across=Vector3.right*.26f;
            Face(a,mid,mid+across,cloth,b);
            Face(mid,back,back+across,cloth,mid+across);
            Face(a,b,b-Vector3.up*.095f,cloth,a-Vector3.up*.095f);
        }
        WharfNet(rope);
        foreach(float x in new[]{-.63f,-.23f}){
            Ring(x,.22f,.09f,.11f,.15f,.17f,plank,8);
            Ring(x,.365f,.09f,.152f,.158f,.042f,rope,8);
            Oval(x,.408f,.09f,.132f,.132f,Wood);
            for(int i=-1;i<=1;i++)
                Ring(x,.41f,.09f+i*.055f,.066f,.046f,.025f,C("b7d0c8"),6,.35f);
        }
    }
    void WharfSkiff(){
        // Cross sections narrow and rise toward the prow and stern.
        float[] stations={-.90f,-.64f,-.22f,.32f,.68f,.91f};
        float[] beams={.018f,.166f,.232f,.22f,.138f,.015f};
        float[] sheer={.41f,.30f,.275f,.28f,.34f,.47f};
        const float center=-.63f;
        for(int i=0;i<stations.Length-1;i++){
            Vector3 Hull(int k,float breadth,float height){
                return new Vector3(stations[k],height,center+beams[k]*breadth);
            }
            int j=i+1;
            foreach(int side in new[]{-1,1}){
                Vector3 keel=Hull(i,side*.33f,.085f), nextKeel=Hull(j,side*.33f,.085f);
                Vector3 rim=Hull(i,side,sheer[i]), nextRim=Hull(j,side,sheer[j]);
                Vector3 stripe=rim-Vector3.up*.045f, nextStripe=nextRim-Vector3.up*.045f;
                Vector3 inner=Hull(i,side*.78f,sheer[i]), nextInner=Hull(j,side*.78f,sheer[j]);
                void SideFace(Vector3 a,Vector3 b,Vector3 c,Vector3 d,Color color){
                    if(side<0)Face(a,b,c,color,d);
                    else Face(d,c,b,color,a);
                }
                SideFace(keel,stripe,nextStripe,nextKeel,Wood);
                SideFace(stripe,rim,nextRim,nextStripe,Teal);
                SideFace(rim,inner,nextInner,nextRim,Sand);
                SideFace(inner,Hull(i,side*.46f,.17f),Hull(j,side*.46f,.17f),nextInner,C("986641"));
            }
            Face(Hull(i,-.46f,.17f),Hull(i,.46f,.17f),Hull(j,.46f,.17f),Wood,Hull(j,-.46f,.17f));
        }
        for(int i=0;i<3;i++)
            Box(-.46f+i*.44f,.224f,center,.081f,.042f,i==1?.42f:.34f,Sand);
    }
    void WharfNet(Color rope){
        const float x=.70f;
        for(int i=0;i<=1;i++)
            Ring(x,.22f,-.19f+i*.99f,.044f,.034f,.88f,Wood,7);
        Box(x,1.02f,.305f,.065f,.055f,1.05f,Wood);
        Vector3 Knot(int col,int row){
            float t=col/6f,drape=t*(1-t);
            return new Vector3(x+.055f*row/3,1.018f-.32f*drape-row*.155f,-.19f+t*.99f);
        }
        void Twine(Vector3 a,Vector3 b){
            Vector3 edge=Vector3.up*.023f;
            Face(a,b,b+edge,rope,a+edge);
            Face(a+edge,b+edge,b,rope,a);
        }
        for(int col=0;col<6;col++){
            Twine(Knot(col,0),Knot(col+1,0));
            Twine(Knot(col,3),Knot(col+1,3));
            for(int row=0;row<3;row++){
                Twine(Knot(col,row),Knot(col+1,row+1));
                Twine(Knot(col,row+1),Knot(col+1,row));
            }
        }
    }
    static readonly string[] earlyHomes = { "Hut", "Shack", "Hovel" };
    static readonly Dictionary<string, Mesh> buildingAssets = new Dictionary<string, Mesh>();
    void ImportedBuilding(string name, float fit,string part=null) {
        string assetKey=part==null ? name : name+"/"+part;
        if (!buildingAssets.TryGetValue(assetKey, out var mesh)) {
            var model = Resources.Load<GameObject>("Buildings/" + name);
            mesh = part==null ? model.GetComponentInChildren<MeshFilter>().sharedMesh :
                System.Array.Find(model.GetComponentsInChildren<MeshFilter>(),f=>f.sharedMesh.name==part).sharedMesh;
            buildingAssets.Add(assetKey, mesh);
        }

        // The Blender meshes have ground-level origins and sit on the common plinth.
        int first = verts.Count;
        var rotation = Quaternion.Euler(0, angle, 0);
        foreach (var vertex in mesh.vertices) verts.Add(V(vertex * fit + Vector3.up * .09f));
        foreach (var normal in mesh.normals) normals.Add(rotation * normal);
        colors.AddRange(mesh.colors32);
        foreach (var index in mesh.triangles) indices.Add(first + index);
    }
    // A low dirt pad keeps the reserved footprint easy to pick. The tied stock leaves most of it bare.
    void HousingPlot(float w, float d, int seed) {
        Box(0,.012f,0,w-.08f,.04f,d-.08f,C("ac916c"));
        float savedAngle = angle;
        angle += (seed % 4) * 90f;
        Color earth = C("b19875");
        Face(new Vector3(-.41f,.054f,-.36f),new Vector3(-.29f,.054f,.17f),
            new Vector3(.48f,.054f,.21f),earth,new Vector3(.72f,.054f,-.32f));
        Face(new Vector3(-.41f,.054f,-.36f),new Vector3(.72f,.054f,-.32f),
            new Vector3(.23f,.054f,-.55f),earth);
        var poles = new[] { new Vector3(-.68f,.10f,-.21f), new Vector3(-.55f,.10f,-.26f), new Vector3(-.62f,.18f,-.18f) };
        foreach (var pole in poles) Beam(pole, pole + new Vector3(.19f,.012f,.98f),.085f,.076f,Wood);
        foreach (float z in new[] { .02f,.47f }) {
            float x = -.62f + (z+.20f)*.19f;
            Box(x,.085f,z,.245f,.133f,.045f,C("ccaf77"));
        }
        // A folded skin with a rolled lip and a loose coil of lashings beside it.
        var p = new Vector3(.19f,.064f,.29f);
        var q = new Vector3(.15f,.071f,.65f);
        var r = new Vector3(.51f,.079f,.70f);
        var tip = new Vector3(.59f,.056f,.35f);
        Face(p,q,r,C("bb9369"),tip);
        Face(q,q+Vector3.up*.083f,r+Vector3.up*.065f,C("997653"),r);
        Face(q+Vector3.up*.083f,q+new Vector3(.015f,.034f,.15f),
            r+new Vector3(-.025f,.025f,.12f),C("d2b18a"),r+Vector3.up*.065f);
        for (int i=0;i<15;i++) {
            float a=i*Mathf.PI/5, b=a+Mathf.PI/5;
            float ra=.116f-i*.003f, rb=ra-.003f;
            Beam(new Vector3(.68f+ra*Mathf.Cos(a),.066f,.02f+ra*Mathf.Sin(a)),
                new Vector3(.68f+rb*Mathf.Cos(b),.068f,.02f+rb*Mathf.Sin(b)),.022f,.02f,C("d6b785"));
        }
        Stone(.57f,.054f,.25f,.105f,.07f,Rock,seed);
        angle = savedAngle;
    }

    public void Building(string key,float w,float d,int level=0,int seed=0){
        if(key=="house" && level == -1){HousingPlot(w,d,seed);return;}
        if(key=="fish"){FishingWharf();return;}
        if(key=="urchin"){UrchinQuay();return;}
        if(key=="bridge"){for(int j=0;j<6;j++)Box(0,.17f,(j-2.5f)*.166f,.98f,.1f,.157f,Wood);for(int i=-1;i<=1;i+=2){Box(i*.45f,.27f,0,.05f,.19f,.96f,Bronze);Ring(i*.43f,0,.40f,.055f,.05f,.60f,Wood,6);}return;}
        if(key=="road"||key=="avenue"||key=="block"){
            Box(0,.012f,0,.997f,.036f,.997f,key=="avenue"?Marble:C("bca782"));
            for(int i=0;i<3;i++)for(int j=0;j<3;j++){float k=CityLand.Hash(i+seed,j+seed);Box((i-1)*.32f,.049f,(j-1)*.32f,.303f,.012f,.296f,Color.Lerp(C("b19e7e"),Sand,k));}
            if(key=="block"){Box(0,.09f,0,.8f,.27f,.15f,Wood);Box(-.32f,.05f,0,.09f,.39f,.18f,Bronze);Box(.32f,.05f,0,.09f,.39f,.18f,Bronze);}return;
        }
        Box(0,.01f,0,w-.08f,.08f,d-.08f,key=="garden"||key=="olive"||key=="pasture"?Leaf:Sand);
        if(key=="sheep"){CardingShed();return;}
        if(key=="dairy"){Dairy();return;}
        if(key=="hunt"){HuntingLodge();return;}
        if(key=="grower"){GrowersLodge();return;}
        if(key=="timber"){TimberMill();return;}
        if(key=="quarry"){MarbleQuarry();return;}
        if(key=="wine"){Winery();return;}
        if(key=="mint"){Mint();return;}
        if(key=="palace" || CitySimulation.IsSanctuary(key)){Courtyard(key);return;}
        if(key=="elite"||key=="hall"){
            const float wall=.80f;
            Box(0,.09f,-d*.42f,w*.84f,.34f,.15f,Marble);
            for(int side=-1;side<=1;side+=2){Box(side*w*.41f,.09f,0,.14f,.32f,d*.87f,Marble);
                Villa(side*w*.28f,.15f,w*.21f,d*.65f,wall,seed+side+3);}
            Villa(0,d*.25f,w*.67f,d*.28f,1.20f,seed);
            for(int col=0;col<5;col++)Column((col-2)*w*.137f,.1f,-d*.02f,.085f,1.08f);
            Gable(0,1.19f,-d*.02f,w*.7f,.7f,.25f,Tile);
            Box(0,.10f,-d*.22f,w*.31f,.065f,d*.13f,Cream);Box(0,.17f,-d*.22f,w*.26f,.012f,d*.095f,Teal);
            Tree(w*.32f,.1f,-d*.32f,1.26f,true,seed);Tree(-w*.32f,.1f,-d*.32f,1.30f,true,seed+4);
            return;}
        if(key=="house"){
            float savedAngle=angle;angle+=new[]{0,90f,180f,0,270f}[Mathf.Abs(seed)%5];
            if (level < earlyHomes.Length) {
                ImportedBuilding(earlyHomes[level], Mathf.Min(w, d) / 2f);
            } else {
                float h=.60f+level*.13f;Villa(-.19f,.08f,1.12f,1.34f,h,seed);
                Villa(.48f,.23f,.55f,.88f,.55f,seed+3);
                Box(.33f,.09f,-.74f,.92f,.22f,.09f,Marble);Box(.79f,.09f,-.47f,.09f,.22f,.63f,Marble);
                Ring(-.45f,.09f,-.75f,.093f,.12f,.19f,Tile,9);Tree(.59f,.09f,-.40f,.60f,false,seed);
                Column(-.53f,.09f,-.65f,.055f,.59f);Column(.05f,.09f,-.65f,.055f,.59f);Box(-.24f,.69f,-.65f,.84f,.085f,.37f,Tile);
            }
            angle=savedAngle;return;
        }
        if(key=="well"){Box(0,.1f,0,1.4f,.14f,1.2f,Marble);Ring(0,.22f,0,.55f,.55f,.2f,Cream,12);Ring(0,.425f,0,.47f,.47f,.012f,Teal,12);Ring(0,.43f,0,.11f,.085f,.58f,Marble);Ring(0,1,0,.13f,.25f,.09f,Bronze);return;}
        if (key=="citadel") { ImportedBuilding("TirynsCitadel",1); return; }
        if (key=="lion-gate" || key=="mycenae-palace") {
            string asset=key=="mycenae-palace"?"MycenaePalace":"LionGate";
            if (key=="mycenae-palace") ImportedBuilding(asset,1,"WalledPalace");
            ImportedBuilding(asset,1,"GateAndTable");
            for (int i=1;i<=Mathf.Min(level,5);i++) ImportedBuilding(asset,1,"FeastCup"+i);
            return;
        }
        if (key=="pottery" || key=="oven") {
            Ring(-.33f,0,.16f,.48f,.28f,.6f,Tile,9);
            Ring(-.33f,.6f,.16f,.28f,.14f,.13f,Roof,9);
            Box(-.33f,.2f,-.23f,.34f,.29f,.08f,Dark);
            Box(.46f,.25f,0,.64f,.12f,.95f,Wood);
            for (int i=0;i<5;i++) Ring(.38f,.32f,-.32f+i*.16f,.04f,.072f,.08f,Tile,8);
            return;
        }
        if(key=="trade"){ImportedBuilding("TradingPost", Mathf.Min(w,d) / 3f);return;}
        if (key == "sculpture") { ImportedBuilding("BronzeSculptor", Mathf.Min(w, d) / 2f); return; }
        if (key == "armor") { ImportedBuilding("Armory", Mathf.Min(w, d) / 2f); return; }
        if (key == "guard") { ImportedBuilding("Watchpost", Mathf.Min(w, d) / 2f); return; }
        if (key == "ranch") { ImportedBuilding("HorseRanch", Mathf.Min(w, d) / 3f); return; }
        if (key == "wharf") { ImportedBuilding("NavalWharf", Mathf.Min(w, d) / 3f); return; }
        if (key == "healer") { ImportedBuilding("Infirmary", Mathf.Min(w, d) / 2f); return; }
        if (key == "press") { ImportedBuilding("OilPress", Mathf.Min(w, d) / 2f); return; }
        if (key == "college") { ImportedBuilding("College", Mathf.Min(w, d) / 3f); return; }
        if (key == "gym") { ImportedBuilding("Gymnasium", Mathf.Min(w, d) / 3f); return; }
        if (key == "podium") { ImportedBuilding("Podium", Mathf.Min(w, d) / 2f); return; }
        if(key=="market"){Villa(0,d*.31f,w*.77f,.7f,.71f,seed);Stall(-.6f,-.41f,1.04f,Wine);Stall(.62f,-.41f,1.04f,Blue);Ring(.94f,.1f,.3f,.14f,.16f,.32f,Tile);return;}
        if(key=="wheat"||key=="onion"||key=="carrot"){
            Box(0,.085f,0,w-.23f,.05f,d-.26f,C("917444"));
            var crop=key=="wheat"?Gold:key=="carrot"?Green:Leaf;
            for(int i=0;i<8;i++)for(int j=0;j<8;j++){
                float x=(i-3.5f)*.321f,z=(j-3.5f)*.321f;float v=CityLand.Hash(i+seed,j);if(i>4&&j>4)continue;
                Ring(x,.13f,z,.084f,.056f,key=="wheat"?.23f+v*.12f:.13f,crop*(.85f+v*.23f),4,.78f);
                if(key=="wheat")Ring(x,.35f+v*.12f,z,.056f,.015f,.095f,Cream*.86f,4);}
            Villa(.83f,.83f,.86f,.85f,.59f,seed);return;}
        if(key=="grape"){for(int k=-1;k<=1;k++){Box(k*.28f,.09f,0,.045f,.5f,.045f,Wood);Stone(k*.28f,.32f,0,.23f,.25f,Green,seed+k);}return;}
        if(key=="garden"||key=="olive"){Tree(0,.09f,0,key=="olive"?1.45f:1.13f,key=="garden",seed);return;}
        if(key=="pasture"||key=="goat"){
            // The live animal is placed separately so it can graze.
            for(int i=-1;i<=1;i+=2)Box(i*.40f,.09f,-.39f,.06f,.19f,.06f,Wood);
            Box(0,.195f,-.39f,.86f,.044f,.035f,Wood);return;
        }
        if(key=="granary"||key=="store"){Villa(-.34f,.05f,w*.51f,d*.78f,1.2f,seed);
            for(int i=0;i<2;i++){float z=(i-.5f)*1.15f;Ring(.78f,.1f,z,.48f,.46f,1.05f,Marble,12);Ring(.78f,1.15f,z,.54f,.045f,.44f,Tile,12);Ring(.78f,.44f,z,.475f,.475f,.052f,Bronze,12);}return;}
        if(key=="theatre"||key=="stadium"){
            int tiers=5;for(int j=0;j<tiers;j++){float rad=w*(.17f+j*.05f);for(int k=0;k<13;k++){float a=(k/12f)*Mathf.PI;
                Box(Mathf.Cos(a)*rad,.09f,Mathf.Sin(a)*rad-d*.18f,.42f,j*.14f+.16f,.33f,Marble);}}
            Box(0,.11f,-d*.28f,w*.62f,.18f,.44f,Tile);return;}
        if(key=="drama"){const float z=.36f;Box(0,.09f,z,w*.8f,.2f,d*.65f,Marble);for(int i=0;i<4;i++)Column(Mathf.Lerp(-w*.31f,w*.31f,i/3f),.29f,z-d*.25f,.09f,.83f);
            Front(0,.29f,z+.28f,w*.69f,.85f,d*.35f,Marble,4);
            Gable(0,1.15f,z,w*.86f,d*.68f,.32f,Tile);return;}
        if(key=="wall"||key=="tower"){float h=key=="wall"?.9f:1.6f;Box(0,.085f,0,w*.78f,h,d*.78f,Rock);for(int i=-1;i<=1;i++)for(int k=-1;k<=1;k++)if(i!=0||k!=0)Box(i*w*.29f,h+.08f,k*d*.29f,.19f,.21f,.19f,Marble);Box(0,.085f,-d*.398f,.29f,.61f,.04f,Dark);return;}
        if(key=="clear"){Stone(0,.1f,0,.35f,.35f,Rock,seed);return;}
        Villa(-.12f,.13f,w*.69f,d*.63f,.89f,seed);
        if(key=="tax"){Column(-.53f,.1f,-.62f,.084f,.65f);Column(.53f,.1f,-.62f,.084f,.65f);Box(0,.77f,-.60f,1.22f,.11f,.53f,Cream);}
        else if(key=="bronze"){Ring(.58f,.1f,-.52f,.29f,.20f,.48f,Rock);Ring(.58f,.58f,-.52f,.15f,.11f,.64f,Tile);}
        else{for(int j=0;j<3;j++)Ring(-.44f+j*.29f,.09f,-.65f,.12f,.15f,.31f,Tile,9);}
    }
    public void Boat(float x,float z,float direction,float size,bool sail) {
        Vector3 prev=origin;float sc=scale,rot=angle;origin+=new Vector3(x,0,z);angle=direction;scale=size;
        Color hull=C("845b3e");Ring(0,.0f,0,.39f,.47f,.22f,hull,8,2.8f,Mathf.PI/8);
        Ring(0,.22f,0,.47f,.43f,.08f,C("a67d4b"),8,2.8f,Mathf.PI/8);Box(0,.30f,0,.53f,.025f,1.78f,Wood);
        for(int k=-2;k<=2;k++)Box(0,.33f,k*.29f,.62f,.045f,.10f,Sand);
        if(sail){Ring(0,.31f,0,.032f,.023f,1.72f,Wood,7);Box(0,1.95f,0,1.22f,.046f,.045f,Wood);
            for(int k=0;k<5;k++){float l=-.56f+k*.225f,r=l+.225f;var a=new Vector3(l,1.91f,0);var b=new Vector3(r,1.91f,0);
                var c=new Vector3(r*.82f,.87f,-.12f);var d=new Vector3(l*.82f,.87f,-.12f);
                var m=new Vector3(l*.95f,1.36f,-.24f);var n=new Vector3(r*.95f,1.36f,-.24f);
                Color cloth=k==1?Wine:Cream;Face(a,b,n,cloth,m);Face(b,a,m,cloth,n);Face(m,n,c,cloth,d);Face(n,m,d,cloth,c);}}
        origin=prev;scale=sc;angle=rot;
    }
    public Mesh Finish(string name){
        var mesh=new Mesh{name=name,indexFormat=verts.Count>65000?IndexFormat.UInt32:IndexFormat.UInt16};mesh.SetVertices(verts);mesh.SetNormals(normals);mesh.SetColors(colors);mesh.SetTriangles(indices,0);mesh.RecalculateBounds();return mesh;
    }
}
