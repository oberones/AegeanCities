#if AEGEAN_BUILD_CHECK
using System.Collections.Generic;
using System.Collections;
using System.Linq;
using UnityEngine;

public partial class AegeanGame {
    Event testPointerEvent;
    void DrawTestPointerEvent(){
        var original=Event.current;
        Event.current=testPointerEvent;
        testPointerEvent=null;
        try{DrawInterface();}finally{Event.current=original;}
    }
    IEnumerator TestCharacterInspection(Report report){
        StartCity(new CitySave(),true);
        paused=true;
        var origin=new Vector2Int(56,37);
        for(int x=54;x<=58;x++)sim.Add("road",x,37);
        sim.Refresh();view.SyncSites();
        view.center=origin;view.zoom=6;view.CameraMove(rail*scale);
        var well=sim.data.sites.First(s=>s.key=="well");
        var college=sim.data.sites.First(s=>s.key=="college");
        var bearer=new CitySimulation.Walker{source=well,role=well.key,pos=origin,next=origin+Vector2Int.right,phase=.8f,service=.7f};
        var scholar=new CitySimulation.Walker{source=college,role=college.key,pos=origin,next=origin+Vector2Int.left,phase=.8f};
        sim.walkers.Add(bearer);sim.walkers.Add(scholar);view.MovePeople(anim);
        Vector2 PointerAt(CitySimulation.Walker walker){
            Vector2 p=Vector2.Lerp(walker.pos,walker.next,walker.phase);
            var model=CityCharacters.Worker(walker.source).Prefab.GetComponent<SkinnedMeshRenderer>();
            var screen=cam.WorldToScreenPoint(new Vector3(p.x,sim.land.Y(origin.x,origin.y)+.035f+model.sharedMesh.bounds.center.y*.46f,p.y));
            cell=view.Pick(screen);
            return new Vector2(screen.x/scale,(Screen.height-screen.y)/scale);
        }
        var at=PointerAt(bearer);
        HandleRightMouse(at,true,false,0);HandleRightMouse(at,false,true,0);
        var first=selectedCharacter;
        bool picked=page=="inspect"&&tool==""&&first?.site==well&&first.Activity=="Giving water to a household"&&first.Walking&&first.Facing=="East";
        yield return null;
        yield return new WaitForEndOfFrame();
        var screenshot=ScreenCapture.CaptureScreenshotAsTexture();
        Write(System.IO.Path.Combine(System.IO.Path.GetTempPath(),"aegean-character-inspection.png"),screenshot.EncodeToPNG());
        Destroy(screenshot);
        bearer.service=0;bearer.next=origin+Vector2Int.up;view.MovePeople(anim);
        bool live=first!=null&&selectedCharacter==first&&first.Activity=="Bringing water to nearby homes"&&first.Walking&&first.Facing=="North";
        at=PointerAt(scholar);
        HandleMapGesture(at,true,true,false);
        // The player chose this individual on press, even if they move before release.
        scholar.phase=.1f;view.MovePeople(anim);
        HandleMapGesture(at,false,false,true);
        bool switched=selectedCharacter!=first&&selectedCharacter?.site==college&&selectedCharacter.Facing=="West";
        sim.walkers.Remove(scholar);view.MovePeople(anim);RefreshCharacterInspection();
        bool retired=selectedCharacter==null&&page=="";
        report.steps.Add(new TestStep("individual character inspection",picked&&live&&switched&&retired,
            $"Picked the serving water bearer between tiles: {picked}. Same individual reported a new action and direction: {live}. Switched to a moving neighbor from the same tile: {switched}. Closed when they left: {retired}."));

        var home=sim.At(30,32);
        var resident=new CitySimulation.Walker{source=home,role=home.key,destination=well,pos=origin,next=origin+Vector2Int.left,phase=.8f};
        sim.walkers.Add(resident);view.MovePeople(anim);
        at=PointerAt(resident);
        HandleRightMouse(at,true,false,0);HandleRightMouse(at,false,true,0);
        var person=selectedCharacter;
        float zoom=view.zoom;
        // Use the actual sidebar controls during an IMGUI pass in the standalone player.
        var buttonPoint=new Vector2(screenW-rail/2,373);
        foreach(var type in new[]{EventType.MouseDown,EventType.MouseUp}){
            testPointerEvent=new Event{type=type,mousePosition=buttonPoint,button=0,clickCount=1};
            yield return new WaitForEndOfFrame();
        }
        yield return null;
        yield return new WaitForEndOfFrame();
        var homePoint=cam.WorldToViewportPoint(new Vector3(30.5f,sim.land.Y(30,32),32.5f));
        bool centered=Vector2.Distance(homePoint,new Vector2(.5f,.5f))<.001f;
        bool keptSheet=person?.site==home&&selectedCharacter==person&&page=="inspect";
        report.steps.Add(new TestStep("character home location",centered&&keptSheet&&view.zoom==zoom,
            $"Clicked a resident's From location during a fountain errand. Centered the house: {centered}. Kept the resident selected: {keptSheet}. Kept zoom: {view.zoom==zoom}."));
        TestHouseholdErrands(report);
    }

    void TestHouseholdErrands(Report report){
        var city=new CitySimulation(new CitySave(),true);
        var home=city.At(30,32);
        bool RoundTrip(string stopKey,string outbound){
            var resident=city.CreateWalker(home);
            var stop=resident.destination;
            if(stop?.key!=stopKey||resident.Activity!=outbound)return false;
            city.walkers.Add(resident);
            bool visited=false;
            for(int tick=0;tick<4000&&city.walkers.Contains(resident);tick++){
                city.Walk(1f/30);
                if(!visited&&resident.destination==home){
                    visited=resident.pos==city.Gate(stop)&&resident.Activity=="Returning home";
                    if(!visited)return false;
                }else if(!visited&&resident.Activity!=outbound)return false;
            }
            return visited&&!city.walkers.Contains(resident)&&resident.pos==city.Gate(home);
        }
        home.water=0;home.food=12;
        bool water=RoundTrip("well","Fetching water from the fountain");
        home.food=0;home.water=12;
        bool food=RoundTrip("market","Going to the agora for food");
        city.data.sites.First(s=>s.key=="market").vendors=2;
        city.data.sites.First(s=>s.key=="well").workers=0;
        var strolling=city.CreateWalker(home);
        bool fallback=strolling.destination==null&&strolling.Activity=="Strolling through the neighborhood";
        report.steps.Add(new TestStep("household errand descriptions",water&&food&&fallback,
            $"Followed the fountain trip home: {water}. Followed the food trip to the agora and back: {food}. Showed a neighborhood stroll with no provider: {fallback}."));
    }

    void TestCharacterCast(Report report){
        int clips=0;var missing=new List<string>();
        foreach(var design in CityCharacters.All){
            var figure=new CharacterFigure(design,null,1);
            var skin=figure.gameObject.GetComponent<SkinnedMeshRenderer>();
            var player=figure.gameObject.GetComponent<Animation>();
            var bones=skin.bones;
            foreach(string name in design.clips){
                var clip=player.GetClip(name);
                if(clip==null||clip.length<=0){missing.Add(design.name+" / "+name);continue;}
                figure.Pose(name,0);
                var positions=System.Array.ConvertAll(bones,b=>b.localPosition);
                var rotations=System.Array.ConvertAll(bones,b=>b.localRotation);
                figure.Pose(name,clip.length*.31f);
                bool moved=false;
                for(int i=0;i<bones.Length;i++)
                    moved|=Quaternion.Angle(rotations[i],bones[i].localRotation)>.12f||Vector3.Distance(positions[i],bones[i].localPosition)>.0001f;
                if(!moved)missing.Add(design.name+" / "+name);else clips++;
            }
            figure.Remove();
        }
        // Render representative silhouettes through the same camera and skinning path as the gallery.
        var samples=new[]{"actor","water-bearer","hoplite","horseman","poseidon","cerberus","hydra","kraken"};
        const int w=240,h=192;
        var sheet=new Texture2D(w*4,h*2,TextureFormat.RGB24,false);
        var tile=RenderTexture.GetTemporary(w,h,0);
        var firstPose=new Texture2D(w,h,TextureFormat.RGB24,false);
        var previous=RenderTexture.active;
        for(int i=0;i<samples.Length;i++){
            var design=CityCharacters.Get(samples[i]);
            var first=view.ShowCharacter(design,design.action,153,0);
            Graphics.Blit(first,tile);RenderTexture.active=tile;
            firstPose.ReadPixels(new Rect(0,0,w,h),0,0,false);
            var image=view.ShowCharacter(design,design.action,153,.55f);
            Graphics.Blit(image,tile);RenderTexture.active=tile;
            sheet.ReadPixels(new Rect(0,0,w,h),i%4*w,(1-i/4)*h,false);
            var before=firstPose.GetPixels32();
            var after=sheet.GetPixels(i%4*w,(1-i/4)*h,w,h);
            int changed=0;
            for(int p=0;p<before.Length;p++)if(Mathf.Abs(after[p].r*255-before[p].r)>12)changed++;
            if(changed<35)missing.Add(samples[i]+" rendered motion");
        }
        sheet.Apply();RenderTexture.active=previous;RenderTexture.ReleaseTemporary(tile);
        for(int i=0;i<samples.Length;i++){
            var pixels=sheet.GetPixels(i%4*w,(1-i/4)*h,w,h);
            int ink=0;
            foreach(var pixel in pixels)
                if(Mathf.Abs(pixel.r-pixels[0].r)+Mathf.Abs(pixel.g-pixels[0].g)>.16f)ink++;
            if(ink<w*h/90)missing.Add(samples[i]+" portrait");
        }
        Write(System.IO.Path.Combine(System.IO.Path.GetTempPath(),"aegean-verified-cast.png"),sheet.EncodeToPNG());
        Destroy(sheet);Destroy(firstPose);view.CloseCharacterPreview();
        report.steps.Add(new TestStep("character performances",missing.Count==0,
            CityCharacters.All.Length+" rigged figures and "+clips+" moving clips. "+string.Join(", ",missing)));
    }
}
#endif
