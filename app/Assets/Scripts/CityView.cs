using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using Object=UnityEngine.Object;

public class CityView {
    public Camera camera;public Texture2D minimap;public Dictionary<string,RenderTexture> icons=new Dictionary<string,RenderTexture>();
    readonly GameObject root;readonly CitySimulation sim;readonly Material stone,walkerMat;
    readonly Dictionary<string,Mesh> models=new Dictionary<string,Mesh>();readonly Dictionary<Site,GameObject> sites=new Dictionary<Site,GameObject>();
    readonly Dictionary<Vector2Int,GameObject> chunks=new Dictionary<Vector2Int,GameObject>();
    readonly Dictionary<CitySimulation.Walker,GameObject> people=new Dictionary<CitySimulation.Walker,GameObject>();
    readonly List<Mesh> own=new List<Mesh>();readonly List<GameObject> forces=new List<GameObject>();readonly Texture2D[] persons;MaterialPropertyBlock tint=new MaterialPropertyBlock();
    GameObject cursor;LineRenderer outline;Material lineMaterial;Mesh personQuad;
    readonly Mesh roadPaving,avenuePaving;
    readonly Material blockedOverlay;
    readonly RenderParams buildableRoad,blockedRoad;
    int lastX=-500,lastZ=-500,lastRadius=-1;float panel;
    public Vector2 center;public float zoom;
    static Color Paint(string c)=>CityMesh.C(c);
    static readonly Color Dry=Paint("b6a879"),Grass=Paint("a1aa71"),Grass2=Paint("8a9d65"),Meadow=Paint("b1b675"),Coast=Paint("d9c69d"),Sea=Paint("3f8e96"),Deep=Paint("307985"),Cliff=Paint("a6a58e");
    public CityView(CitySimulation city,Camera cam,float panelWidth) {
        sim=city;camera=cam;panel=panelWidth;root=new GameObject("City landscape");stone=new Material(Resources.Load<Shader>("CitySurface"));
        walkerMat=new Material(Resources.Load<Shader>("CitySprite"));persons=new[]{"peddler","actor","carrier","soldier","enemy"}.Select(s=>Resources.Load<Texture2D>("Walkers/"+s)).ToArray();
        center=new Vector2(sim.data.cx,sim.data.cz);zoom=sim.data.zoom;
        camera.orthographic=true;camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=Deep;camera.nearClipPlane=.1f;camera.farClipPlane=220;
        camera.cullingMask=~(1<<8);camera.allowHDR=false;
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
        MakeIcons();MakeAtlas();CameraMove(panelWidth);SyncSites();personQuad=MakeQuad();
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
    Mesh MakeQuad(){
        var mesh=new Mesh{name="Walker plane"};mesh.vertices=new[]{new Vector3(-.5f,0,0),new Vector3(-.5f,1,0),new Vector3(.5f,1,0),new Vector3(.5f,0,0)};mesh.uv=new[]{new Vector2(0,0),new Vector2(0,1),new Vector2(1,1),new Vector2(1,0)};mesh.colors=new[]{Color.white,Color.white,Color.white,Color.white};mesh.triangles=new[]{0,1,2,0,2,3};mesh.RecalculateBounds();own.Add(mesh);return mesh;
    }
    Mesh Model(string key,int level,int seed,int width=0,int depth=0){
        string id=key+level+"."+seed+"."+width+"."+depth; if(models.TryGetValue(id,out var result))return result;
        var m=new CityMesh();var rule=sim.rules[key];m.Building(key,width>0?width:rule.w,depth>0?depth:rule.h,level,seed);result=m.Finish(key);models[id]=result;own.Add(result);return result;
    }
    GameObject Shape(string name,Mesh mesh,Material mat,Transform parent){
        var go=new GameObject(name);go.transform.SetParent(parent,false);go.AddComponent<MeshFilter>().sharedMesh=mesh;go.AddComponent<MeshRenderer>().sharedMaterial=mat;return go;
    }
    void MakeIcons(){
        var cameraGo=new GameObject("Palette camera");var preview=cameraGo.AddComponent<Camera>();preview.enabled=false;preview.cullingMask=1<<8;preview.orthographic=true;preview.clearFlags=CameraClearFlags.SolidColor;preview.backgroundColor=new Color(0,0,0,0);
        // A separate layer allows previews to use the exact models placed in the city.
        Vector3 basePos=new Vector3(400,0,400);
        foreach(var r in sim.rules.Values){
            var obj=Shape("Preview "+r.key,Model(r.key,1,2),stone,root.transform);obj.layer=8;obj.transform.position=basePos;
            var bounds=obj.GetComponent<MeshRenderer>().bounds;var focus=bounds.center;
            preview.transform.rotation=Quaternion.Euler(33, -42,0);preview.transform.position=focus-preview.transform.forward*22;
            var rt=new RenderTexture(176,128,16,RenderTextureFormat.ARGB32){antiAliasing=2};rt.Create();preview.targetTexture=rt;preview.aspect=176f/128;
            preview.orthographicSize=Mathf.Max(.78f,Mathf.Max(r.w,r.h)*.57f+bounds.size.y*.20f);
            preview.Render();icons[r.key]=rt;obj.SetActive(false);Object.Destroy(obj);
        }
        preview.targetTexture=null;Object.Destroy(cameraGo);
    }
    void MakeAtlas(){
        if(minimap==null)minimap=new Texture2D(sim.land.size,sim.land.size,TextureFormat.RGBA32,false){filterMode=FilterMode.Bilinear};
        int n=sim.land.size;var pixels=new Color32[n*n];
        for(int z=0;z<n;z++)for(int x=0;x<n;x++){
            var land=sim.land.Get(x,z);Color c=LandColor(x,z,land);var s=sim.At(x,z);
            if(s!=null)c=s.Road?CityMesh.Cream:s.key=="temple"?CityMesh.Marble:CityMesh.Roof;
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
    public void Invalidate(int x,int z){var k=new Vector2Int(x/12,z/12);if(chunks.TryGetValue(k,out var go)){DropChunk(go);chunks.Remove(k);}lastX=-500;MakeAtlas();}
    void DropChunk(GameObject go){Object.Destroy(go.GetComponent<MeshFilter>().sharedMesh);Object.Destroy(go);}
    GameObject Chunk(int cx,int cz){
        var m=new CityMesh();int n=sim.land.size;
        for(int z=cz*12;z<Math.Min(n,(cz+1)*12);z++)for(int x=cx*12;x<Math.Min(n,(cx+1)*12);x++){
            var type=sim.land.Get(x,z);float y=sim.land.Y(x,z),v=CityLand.Hash(x,z);Color c=LandColor(x,z,type);
            if(type==Land.Outside)continue;
            m.origin=new Vector3(x,y,z);float lo=-.5f,hi=.5f;
            var a=new Vector3(lo,0,lo);var b=new Vector3(lo,0,hi);var e=new Vector3(hi,0,hi);var d=new Vector3(hi,0,lo);
            m.Face(a,b,e,c,d);
            if(type==Land.Water){
                if(sim.data.map<0&&((x==22&&z==38)||(x==19&&z==43)||(x==23&&z==46)))m.Boat(0,0,x*13,1.04f,x!=23);
                if(v>.42f){float s=CityLand.Hash(x,z,7);m.Box(s*.42f-.21f,.009f,v*.4f-.2f,.08f+v*.51f,.006f,.018f,Color.Lerp(c,CityMesh.Cream,.14f+v*.16f));}
                foreach(var dir in CitySimulation.Dirs){var beside=sim.land.Get(x+dir.x,z+dir.y);if(beside!=Land.Water&&beside!=Land.Outside){m.Box(dir.x*.44f,.022f,dir.y*.44f,dir.x==0?.96f:.115f,.018f,dir.y==0?.96f:.115f,Paint("b7d6bb"));}}
            }else{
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
            var mesh=Model(s.key,s.level,(s.x*13+s.z)%5,s.width,s.depth);
            if(!sites.TryGetValue(s,out var go)){go=Shape(s.rule.label,mesh,stone,root.transform);sites[s]=go;}else go.GetComponent<MeshFilter>().sharedMesh=mesh;
            go.transform.position=new Vector3(s.x+(s.W-1)*.5f,sim.land.Y(s.x,s.z)+.012f,s.z+(s.H-1)*.5f);go.transform.rotation=Quaternion.Euler(0,s.rotated?90:0,0);go.transform.localScale=Vector3.one;
        }
        sim.changed.Clear();MakeAtlas();
    }
    public void CameraMove(float panelWidth){
        panel=panelWidth;float frac=Mathf.Clamp(panel/Screen.width,.15f,.42f);
        camera.rect=new Rect(0,0,1-frac,1);camera.orthographicSize=zoom;camera.transform.rotation=Quaternion.Euler(34,-45,0);
        center=new Vector2(Mathf.Clamp(center.x,2,sim.land.size-3),Mathf.Clamp(center.y,2,sim.land.size-3));
        Vector3 p=new Vector3(center.x,sim.land.Y(Mathf.RoundToInt(center.x),Mathf.RoundToInt(center.y)),center.y);
        camera.transform.position=p-camera.transform.forward*68;
        int cx=(int)center.x/12,cz=(int)center.y/12,r=Mathf.CeilToInt(zoom*(Mathf.Max(camera.aspect,1)+1)/12)+1;
        if(cx==lastX&&cz==lastZ&&r==lastRadius)return;lastX=cx;lastZ=cz;lastRadius=r;
        foreach(var k in chunks.Keys.Where(k=>Math.Abs(k.x-cx)>r+1||Math.Abs(k.y-cz)>r+1).ToArray()){DropChunk(chunks[k]);chunks.Remove(k);}
        int end=(sim.land.size-1)/12;
        for(int z=Mathf.Max(0,cz-r);z<=Mathf.Min(end,cz+r);z++)for(int x=Mathf.Max(0,cx-r);x<=Mathf.Min(end,cx+r);x++){var key=new Vector2Int(x,z);if(!chunks.ContainsKey(key))chunks[key]=Chunk(x,z);}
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
    public void MovePeople(float time){
        foreach(var w in people.Keys.Where(w=>!sim.walkers.Contains(w)).ToArray()){Object.Destroy(people[w]);people.Remove(w);}
        foreach(var w in sim.walkers){
            if(!people.TryGetValue(w,out var go)){go=Shape("Citizen",personQuad,walkerMat,root.transform);people[w]=go;
                var rend=go.GetComponent<MeshRenderer>();rend.shadowCastingMode=ShadowCastingMode.Off;rend.receiveShadows=false;}
            var pos=Vector2.Lerp(new Vector2(w.pos.x,w.pos.y),new Vector2(w.next.x,w.next.y),w.phase);
            go.transform.rotation=camera.transform.rotation;go.transform.localScale=Vector3.one*1.05f;
            int x=w.pos.x,z=w.pos.y;go.transform.position=new Vector3(pos.x,sim.land.Y(x,z)+.075f,pos.y)+camera.transform.up*(-.25f);
            Vector2Int d=w.next-w.pos;int direction=d.x>0?3:d.x<0?7:d.y>0?1:5;
            int fr=Mathf.FloorToInt(time*9+w.source.x)%12,kind=w.role=="market"?0:w.role=="college"?1:2;
            tint.SetTexture("_MainTex",persons[kind]);tint.SetVector("_MainTex_ST",new Vector4(1f/8,1f/12,direction/8f,(11-fr)/12f));go.GetComponent<MeshRenderer>().SetPropertyBlock(tint);
        }
    }
    public void DrawCompanies(float time){
        int used=0;
        void Unit(float x,float z,int slot,bool enemy){
            GameObject go;
            if(used==forces.Count){go=Shape("Company",personQuad,walkerMat,root.transform);forces.Add(go);}else go=forces[used];
            go.SetActive(true);used++;int row=slot/4,col=slot%4;x+=col*.31f;z+=row*.30f;
            go.transform.rotation=camera.transform.rotation;go.transform.localScale=Vector3.one*1.3f;
            go.transform.position=new Vector3(x,sim.land.Y(Mathf.RoundToInt(x),Mathf.RoundToInt(z))+.09f,z)-camera.transform.up*.28f;
            tint.SetTexture("_MainTex",persons[enemy?4:3]);tint.SetVector("_MainTex_ST",new Vector4(1f/8,1f/12,(enemy?3:7)/8f,(11-(Mathf.FloorToInt(time*8+slot)%12))/12f));
            go.GetComponent<MeshRenderer>().SetPropertyBlock(tint);
        }
        foreach(var u in sim.data.companies)for(int n=0;n<Mathf.Min(8,Mathf.CeilToInt((float)u.hp/sim.figures[u.kind].hp));n++)Unit(u.x,u.z,n,false);
        if(sim.data.raiders>0&&sim.data.invaderPlaced)for(int n=0;n<Mathf.Min(12,Mathf.CeilToInt((float)sim.data.enemyHp/sim.figures["Non Player Greek Hoplite"].hp));n++)Unit(sim.data.invaderX,sim.data.invaderZ,n,true);
        for(int i=used;i<forces.Count;i++)forces[i].SetActive(false);
    }
    public void Dispose(){foreach(var rt in icons.Values){rt.Release();Object.Destroy(rt);}foreach(var o in own)Object.Destroy(o);foreach(var go in chunks.Values)Object.Destroy(go.GetComponent<MeshFilter>().sharedMesh);
        Object.Destroy(minimap);Object.Destroy(stone);Object.Destroy(walkerMat);Object.Destroy(blockedOverlay);Object.Destroy(lineMaterial);root.SetActive(false);Object.Destroy(root);}
}
