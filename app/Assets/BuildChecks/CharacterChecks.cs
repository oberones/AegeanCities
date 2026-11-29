#if AEGEAN_BUILD_CHECK
using System.Collections.Generic;
using UnityEngine;

public partial class AegeanGame {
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
