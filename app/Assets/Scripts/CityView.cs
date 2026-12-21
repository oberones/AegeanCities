using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using Object=UnityEngine.Object;

public partial class CityView {
    const int SiteLayer=10;
    public Camera camera;public Texture2D minimap;
    readonly Dictionary<(string, int), RenderTexture> icons = new Dictionary<(string, int), RenderTexture>();
    public RenderTexture Icon(string key, int level = 0) => icons[(key, key == "house" ? level : 0)];
    readonly GameObject root;readonly CitySimulation sim;readonly Material stone,walkerMat;
    readonly Dictionary<string,Mesh> models=new Dictionary<string,Mesh>();readonly Dictionary<Site,GameObject> sites=new Dictionary<Site,GameObject>();
    readonly Dictionary<Vector2Int,GameObject> chunks=new Dictionary<Vector2Int,GameObject>();
    readonly List<Mesh> own=new List<Mesh>();
    GameObject cursor;LineRenderer outline;Material lineMaterial;
    readonly Mesh roadPaving,avenuePaving,clearFootprint;
    readonly Material blockedOverlay;
    readonly RenderParams buildableRoad,blockedRoad,clearTint;
    int lastX=-500,lastZ=-500,lastRadius=-1;float panel;
    public Vector2 center;public float zoom;
    static Color Paint(string c)=>CityMesh.C(c);
    static readonly Color Dry=Paint("b6a879"),Grass=Paint("a1aa71"),Grass2=Paint("8a9d65"),Meadow=Paint("b1b675"),Coast=Paint("d9c69d"),Sea=Paint("3f8e96"),Deep=Paint("307985"),Cliff=Paint("a6a58e");
    public CityView(CitySimulation city,Camera cam,float panelWidth) {
        sim=city;camera=cam;panel=panelWidth;root=new GameObject("City landscape");stone=new Material(Resources.Load<Shader>("CitySurface"));
        walkerMat=new Material(Resources.Load<Shader>("CitySprite"));
        center=new Vector2(sim.data.cx,sim.data.cz);zoom=sim.data.zoom;
        camera.orthographic=true;camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=Deep;camera.nearClipPlane=.1f;camera.farClipPlane=220;
        camera.cullingMask=~((1<<8)|(1<<9));camera.allowHDR=false;
        QualitySettings.shadowDistance=100;QualitySettings.shadows=ShadowQuality.All;QualitySettings.shadowResolution=ShadowResolution.High;QualitySettings.shadowCascades=2;
        RenderSettings.ambientLight=new Color(.85f,.84f,.80f);
        var sunlight=new GameObject("Afternoon sun");sunlight.transform.SetParent(root.transform);var light=sunlight.AddComponent<Light>();light.type=LightType.Directional;light.intensity=1.1f;light.transform.rotation=Quaternion.Euler(52,-30,0);light.shadows=LightShadows.Soft;light.shadowStrength=.52f;light.shadowBias=.028f;light.shadowNormalBias=.18f;
        cursor=new GameObject("Placement boundary");cursor.transform.SetParent(root.transform);outline=cursor.AddComponent<LineRenderer>();outline.positionCount=4;outline.loop=true;outline.widthMultiplier=.065f;
        lineMaterial=new Material(Resources.Load<Shader>("CitySprite"));outline.sharedMaterial=lineMaterial;outline.useWorldSpace=true;cursor.SetActive(false);
        roadPaving=Model("road",1,2);avenuePaving=Model("avenue",1,2);
        blockedOverlay=new Material(walkerMat);
        blockedOverlay.SetInt("_DepthTest",(int)CompareFunction.Always);
        buildableRoad=PreviewStyle(walkerMat,new Color(.53f,1.3f,1.23f,.5f));
        blockedRoad=PreviewStyle(blockedOverlay,new Color(1.35f,.44f,.42f,.57f));
        var tile = new CityMesh();
        tile.Face(new Vector3(-.5f,0,-.5f),new Vector3(-.5f,0,.5f),new Vector3(.5f,0,.5f),Color.white,new Vector3(.5f,0,-.5f));
        clearFootprint = tile.Finish("Clear land footprint");
        own.Add(clearFootprint);
        clearTint = PreviewStyle(blockedOverlay, new Color(.95f,.41f,.18f,.52f));
        MakeIcons();MakeAtlas();CameraMove(panelWidth);SyncSites();
    }
    RenderParams PreviewStyle(Material material,Color color){
        var properties=new MaterialPropertyBlock();
        properties.SetColor("_Color",color);
        return new RenderParams(material){camera=camera,matProps=properties,shadowCastingMode=ShadowCastingMode.Off,receiveShadows=false};
    }
    public void PreviewRoad(string tool,IEnumerable<Vector2Int> path,bool rotated){
        int remaining=sim.data.coins,cost=sim.rules[tool].cost;
        var mesh=tool=="avenue"?avenuePaving:roadPaving;
        var rotation=rotated?Quaternion.Euler(0,90,0):Quaternion.identity;
        foreach(var p in path){
            bool available=remaining>=cost&&sim.CanPlace(tool,p.x,p.y,rotated,out _);
            if(available)remaining-=cost;
            else {
                var existing=sim.At(p.x,p.y);
                if(existing?.Road==true&&(tool=="road"||existing.key=="avenue"))continue;
            }
            var position=new Vector3(p.x,sim.land.Y(p.x,p.y)+.09f,p.y);
            Graphics.RenderMesh(available?buildableRoad:blockedRoad,mesh,0,Matrix4x4.TRS(position,rotation,Vector3.one));
        }
    }
    public void PreviewClear(CitySimulation.LandClearance targets) {
        void Tint(int x, int z, int width, int depth) {
            var center = new Vector3(x + (width - 1) * .5f, sim.land.Y(x,z) + .12f, z + (depth - 1) * .5f);
            var matrix = Matrix4x4.TRS(center, Quaternion.identity, new Vector3(width - .06f, 1, depth - .06f));
            Graphics.RenderMesh(clearTint, clearFootprint, 0, matrix);
        }
        foreach (var site in targets.sites) Tint(site.x, site.z, site.W, site.H);
        foreach (var tree in targets.woods) Tint(tree.x, tree.y, 1, 1);
    }
    Mesh Model(string key,int level,int seed){
        string id=key+level+"."+seed; if(models.TryGetValue(id,out var result))return result;
        if(sim.Atlantean || key=="god12" || key=="god13") {
            var asset=IslandModel(key+(key=="house" || key=="elite"?level.ToString():""));
            if(asset!=null)return asset;
        }
        var m=new CityMesh();var rule=sim.rules[key];m.Building(key,rule.w,rule.h,level,seed);result=m.Finish(key);models[id]=result;own.Add(result);return result;
    }
    GameObject Shape(string name,Mesh mesh,Material mat,Transform parent){
        var go=new GameObject(name);go.transform.SetParent(parent,false);go.AddComponent<MeshFilter>().sharedMesh=mesh;go.AddComponent<MeshRenderer>().sharedMaterial=mat;return go;
    }
    void MakeIcons(){
        var cameraGo=new GameObject("Palette camera");var preview=cameraGo.AddComponent<Camera>();preview.enabled=false;preview.cullingMask=1<<8;preview.orthographic=true;preview.clearFlags=CameraClearFlags.SolidColor;preview.backgroundColor=new Color(0,0,0,0);
        // A separate layer allows previews to use the exact models placed in the city.
        Vector3 basePos=new Vector3(400,0,400);
        void RenderIcon(BuildingRule r, int level, int seed) {
            var obj=Shape("Preview "+r.key,Model(r.key,level,seed),stone,root.transform);obj.layer=8;obj.transform.position=basePos;
            var bounds=obj.GetComponent<MeshRenderer>().bounds;var focus=bounds.center;
            preview.transform.rotation=Quaternion.Euler(33, -42,0);preview.transform.position=focus-preview.transform.forward*22;
            var rt=new RenderTexture(176,128,16,RenderTextureFormat.ARGB32){antiAliasing=2};rt.Create();preview.targetTexture=rt;preview.aspect=176f/128;
            preview.orthographicSize=Mathf.Max(.78f,Mathf.Max(r.w,r.h)*.57f+bounds.size.y*.20f);
            preview.Render();icons[(r.key, r.key == "house" ? level : 0)]=rt;obj.SetActive(false);Object.Destroy(obj);
        }
        foreach (var r in sim.rules.Values) {
            if (r.key == "house") {
                for (int level = -1; level <= 6; level++) RenderIcon(r, level, 0);
            } else RenderIcon(r, 1, 2);
        }
        preview.targetTexture=null;Object.Destroy(cameraGo);
    }
    readonly Dictionary<string,GameObject> storyObjects=new Dictionary<string,GameObject>();

    void DrawEpisodeSites() {
        if (sim.Start.episode?.id=="horse") {
            DrawHorse();
            return;
        }
        if (sim.Start.episode?.id!="cadmus") return;
        if (!storyObjects.TryGetValue("serpent",out var guardian)) {
            var mesh=new CityMesh();
            for (int i=0;i<38;i++) {
                float a=i*.38f, radius=1.5f-i*.032f;
                float lift=i<28 ? .04f*i : 1.12f+.17f*(i-28);
                mesh.Ring(Mathf.Cos(a)*radius,lift,Mathf.Sin(a)*radius,.3f,.24f,.4f,
                    i%5==0 ? CityMesh.Gold : CityMesh.Dark,9);
            }
            mesh.Box(0,2.72f,.42f,.78f,.46f,1.12f,CityMesh.Dark);
            foreach (int side in new[]{-1,1}) {
                mesh.Box(.36f*side,2.96f,.6f,.1f,.13f,.16f,CityMesh.Gold);
                mesh.Ring(.21f*side,2.43f,.84f,.01f,.08f,.3f,CityMesh.Cream,6);
            }
            var serpent=mesh.Finish("Guardian of the marble spring");
            own.Add(serpent);
            guardian=storyObjects["serpent"]=Shape("serpent",serpent,stone,root.transform);
            var spring=sim.Start.layout.places.First(p=>p.id=="spring").gate;
            guardian.transform.position=new Vector3(spring.x,sim.land.Y(spring.x,spring.y),spring.y);
        }
        guardian.SetActive(sim.QuarryBlocked);
    }

    void DrawHorse() {
        bool built=sim.data.run.active.fulfilled.Contains("horse");
        if (!storyObjects.TryGetValue("horse",out var horse)) {
            if (!built) return;
            var m=new CityMesh();
            m.Box(0,.4f,0,3.8f,.24f,1.65f,CityMesh.Wood);
            foreach (int side in new[]{-1,1}) foreach (int end in new[]{-1,1}) {
                float x=end*1.16f, z=side*.57f;
                m.Box(x,.6f,z,.28f,1.84f,.28f,CityMesh.Wood);
                m.Box(x,.02f,z*1.55f,.56f,.59f,.24f,CityMesh.Dark);
                m.Box(x,.23f,z*1.76f,.18f,.18f,.09f,CityMesh.Gold);
            }
            for (int i=0;i<9;i++) {
                float width=1.48f-.036f*(i-4)*(i-4);
                m.Box(0,2+i*.16f,0,3.25f,width*.11f,width,i%2==0?CityMesh.Wood:CityMesh.Bronze);
            }
            for (int i=0;i<9;i++) {
                m.Box(1.09f+.075f*i,3+i*.18f,0,1.04f,.2f,.81f,CityMesh.Wood);
                m.Box(.51f+.075f*i,3+i*.18f,0,.28f,.22f,.46f,CityMesh.Wine);
            }
            m.Box(2.15f,4.27f,0,1.57f,.72f,.86f,CityMesh.Bronze);
            foreach (int side in new[]{-1,1}) {
                m.Box(1.64f,4.95f,side*.27f,.19f,.46f,.16f,CityMesh.Wood);
                m.Box(2.1f,4.65f,side*.44f,.15f,.13f,.055f,CityMesh.Dark);
            }
            var model=m.Finish("Hollow horse");
            own.Add(model);
            horse=storyObjects["horse"]=Shape("Horse of Troy",model,stone,root.transform);
            var yard=sim.Start.layout.places.First(p=>p.id=="horse").gate;
            horse.transform.position=new Vector3(yard.x,sim.land.Y(yard.x,yard.y),yard.y);
        }
        horse.SetActive(built);
    }

    void MakeAtlas(){
        if(minimap==null)minimap=new Texture2D(sim.land.width,sim.land.depth,TextureFormat.RGBA32,false){filterMode=FilterMode.Bilinear};
        int n=sim.land.width;var pixels=new Color32[sim.land.cells.Length];
        for(int z=0;z<sim.land.depth;z++)for(int x=0;x<n;x++){
            var land=sim.land.Get(x,z);Color c=LandColor(x,z,land);var s=sim.At(x,z);
            if(s!=null)c=s.awaitingHousehold?CityMesh.Sand:s.Road?CityMesh.Cream:s.key=="temple"?CityMesh.Marble:CityMesh.Roof;
            pixels[z*n+x]=c;
        }minimap.SetPixels32(pixels);minimap.Apply();
    }
    Color LandColor(int x,int z,Land l){
        float n=Mathf.PerlinNoise(x*.15f,z*.15f);float t=CityLand.Hash(x,z)*.22f+n*.78f;
        switch(l){
            case Land.Water:return Color.Lerp(Deep,Sea,t);
            case Land.Outside:return Deep*.71f;case Land.Coast:return Coast;case Land.Meadow:return Color.Lerp(Grass,Meadow,t);
            case Land.Rock:case Land.Cliff:return Color.Lerp(Dry,Cliff,t);
            case Land.Plain:return Color.Lerp(Dry,Grass,t*.83f);case Land.Wood:return Color.Lerp(Grass2,Grass,t);
            default:return Color.Lerp(Grass2,Dry,t*.88f);
        }
    }
    public void RefreshClearedLand(CitySimulation.LandClearance targets) {
        foreach (var tree in targets.woods) {
            var chunk = new Vector2Int(tree.x / 12, tree.y / 12);
            if (chunks.TryGetValue(chunk, out var go)) {
                DropChunk(go);
                chunks.Remove(chunk);
                lastX = -500;
            }
        }
        SyncSites();
    }
    void DropChunk(GameObject go){Object.Destroy(go.GetComponent<MeshFilter>().sharedMesh);Object.Destroy(go);}
    GameObject Chunk(int cx,int cz){
        var m=new CityMesh();int n=sim.land.width;
        for(int z=cz*12;z<Math.Min(sim.land.depth,(cz+1)*12);z++)for(int x=cx*12;x<Math.Min(n,(cx+1)*12);x++){
            var type=sim.land.Get(x,z);float y=sim.land.Y(x,z),v=CityLand.Hash(x,z);Color c=LandColor(x,z,type);
            if(type==Land.Outside)continue;
            m.origin=new Vector3(x,y,z);float lo=-.5f,hi=.5f;
            var a=new Vector3(lo,0,lo);var b=new Vector3(lo,0,hi);var e=new Vector3(hi,0,hi);var d=new Vector3(hi,0,lo);
            m.Face(a,b,e,c,d);
            if(type==Land.Water){
                if (sim.land.approaches.Contains(new Vector2Int(x,z))) m.Boat(0,0,x*13,1.04f,true);
                if(v>.42f){float s=CityLand.Hash(x,z,7);m.Box(s*.42f-.21f,.009f,v*.4f-.2f,.08f+v*.51f,.006f,.018f,Color.Lerp(c,CityMesh.Cream,.14f+v*.16f));}
                foreach(var dir in CitySimulation.Dirs){var beside=sim.land.Get(x+dir.x,z+dir.y);if(beside!=Land.Water&&beside!=Land.Outside){m.Box(dir.x*.44f,.022f,dir.y*.44f,dir.x==0?.96f:.115f,.018f,dir.y==0?.96f:.115f,Paint("b7d6bb"));}}
            }else{
                if(!sim.InDistrict(x,z))m.Box(0,.009f,0,1,.015f,1,Paint("907f60"));
                for(int j=0;j<4;j++){var dir=CitySimulation.Dirs[j];float other=sim.land.Y(x+dir.x,z+dir.y);if(y-other>.02f){
                    Vector3 side=new Vector3(dir.x,0,dir.y)*.5f, edge=new Vector3(-dir.y,0,dir.x)*.5f;var down=Vector3.down*(y-other);
                    m.Face(side-edge,side+edge,side+edge+down,Color.Lerp(CityMesh.Sand,Cliff,.52f),side-edge+down);}}
                if(type==Land.Wood){float h=1.15f+v*1.2f;m.Tree(v*.4f-.2f,.02f,CityLand.Hash(z,x)*.55f-.26f,h,v>.52f,x+z);}
                else if(type==Land.Rock||type==Land.Cliff){m.Stone(0,0,0,.52f+v*.32f,.4f+v*.8f,Cliff,x*9+z);if(v>.6f)m.Stone(.28f,0,-.3f,.31f,.37f,CityMesh.Rock,z);}
                else if(v>.76f&&sim.At(x,z)==null){for(int j=0;j<3;j++)m.Ring(j*.085f,.01f,v*.22f,.038f,0,.06f+v*.08f,CityMesh.Leaf,3);}
            }
        }
        var go=Shape("Land "+cx+" "+cz,m.Finish("Land"),stone,root.transform);go.GetComponent<MeshRenderer>().shadowCastingMode=ShadowCastingMode.On;return go;
    }
    public void SyncSites(){
        foreach(var s in sites.Keys.Where(k=>!sim.data.sites.Contains(k)).ToArray()){Object.Destroy(sites[s]);sites.Remove(s);}
        foreach(var s in sim.data.sites){
            if(sites.ContainsKey(s)&&!sim.changed.Contains(s))continue;
            int level=s.awaitingHousehold ? -1 : s.level;
            var mesh=Model(s.key,level,(s.x*13+s.z)%5);
            if(!sites.TryGetValue(s,out var go)){
                go=Shape(s.rule.label,mesh,stone,root.transform);sites[s]=go;
                if(!s.Road){go.layer=SiteLayer;go.AddComponent<MeshCollider>();}
            }else go.GetComponent<MeshFilter>().sharedMesh=mesh;
            if(!s.Road)go.GetComponent<MeshCollider>().sharedMesh=mesh;
            var midpoint=s.Center;
            go.transform.position=new Vector3(midpoint.x,sim.land.Y(s.x,s.z)+.012f,midpoint.y);go.transform.rotation=Quaternion.Euler(0,s.rotated?90:0,0);go.transform.localScale=CitySimulation.MonumentKey(s.key)?
                new Vector3(1,.28f+.24f*s.progress,1):Vector3.one;
        }
        sim.changed.Clear();SyncLivestock();MakeAtlas();
    }
    public void CameraMove(float panelWidth){
        panel=panelWidth;float frac=Mathf.Clamp(panel/Screen.width,.15f,.42f);
        camera.rect=new Rect(0,0,1-frac,1);camera.orthographicSize=zoom;camera.transform.rotation=Quaternion.Euler(34,-45,0);
        center=new Vector2(Mathf.Clamp(center.x,0,sim.land.width-1),Mathf.Clamp(center.y,0,sim.land.depth-1));
        Vector3 p=new Vector3(center.x,sim.land.Y(Mathf.RoundToInt(center.x),Mathf.RoundToInt(center.y)),center.y);
        camera.transform.position=p-camera.transform.forward*68;
        int cx=(int)center.x/12,cz=(int)center.y/12,r=Mathf.CeilToInt(zoom*(Mathf.Max(camera.aspect,1)+1)/12)+1;
        if(cx==lastX&&cz==lastZ&&r==lastRadius)return;lastX=cx;lastZ=cz;lastRadius=r;
        foreach(var k in chunks.Keys.Where(k=>Math.Abs(k.x-cx)>r+1||Math.Abs(k.y-cz)>r+1).ToArray()){DropChunk(chunks[k]);chunks.Remove(k);}
        int end=(sim.land.width-1)/12;
        for(int z=Mathf.Max(0,cz-r);z<=Mathf.Min((sim.land.depth-1)/12,cz+r);z++)for(int x=Mathf.Max(0,cx-r);x<=Mathf.Min(end,cx+r);x++){var key=new Vector2Int(x,z);if(!chunks.ContainsKey(key))chunks[key]=Chunk(x,z);}
    }
    public Vector2Int Pick(Vector2 screen){
        var ray=camera.ScreenPointToRay(screen);var v=ray.origin+ray.direction*(-ray.origin.y/ray.direction.y);
        for(int k=0;k<3;k++){float y=sim.land.Y(Mathf.RoundToInt(v.x),Mathf.RoundToInt(v.z));v=ray.origin+ray.direction*((y-ray.origin.y)/ray.direction.y);}
        return new Vector2Int(Mathf.RoundToInt(v.x),Mathf.RoundToInt(v.z));
    }
    public void Highlight(int x,int z,int w,int h,bool ok,bool show){
        cursor.SetActive(show);if(!show)return;float y=sim.land.Y(x,z)+.12f;float a=x-.48f,b=z-.48f;
        outline.startColor=outline.endColor=ok?Paint("ffe4a2"):Paint("ec7869");outline.SetPositions(new[]{new Vector3(a,y,b),new Vector3(a+w,y,b),new Vector3(a+w,y,b+h),new Vector3(a,y,b+h)});
    }
    public void Dispose(){CloseCharacterPreview();foreach(var rt in icons.Values){rt.Release();Object.Destroy(rt);}foreach(var o in own)Object.Destroy(o);foreach(var go in chunks.Values)Object.Destroy(go.GetComponent<MeshFilter>().sharedMesh);
        Object.Destroy(minimap);Object.Destroy(stone);Object.Destroy(walkerMat);Object.Destroy(blockedOverlay);Object.Destroy(lineMaterial);root.SetActive(false);Object.Destroy(root);}
}
