using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class CraftBuild {
    public static void Build(){
        try{
            PlayerSettings.productName="Aegean Cities";PlayerSettings.companyName="Coastal Workshop";PlayerSettings.bundleVersion="1.0";
            PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Standalone,"local.coastal.aegeancities");
            PlayerSettings.defaultScreenWidth=1600;PlayerSettings.defaultScreenHeight=960;PlayerSettings.fullScreenMode=FullScreenMode.Windowed;
            PlayerSettings.resizableWindow=true;PlayerSettings.runInBackground=true;PlayerSettings.colorSpace=ColorSpace.Gamma;
            PlayerSettings.macRetinaSupport=true;
            QualitySettings.antiAliasing=4;QualitySettings.vSyncCount=0;
            foreach(var id in AssetDatabase.FindAssets("t:Texture2D",new[]{"Assets/Resources"})){
                string p=AssetDatabase.GUIDToAssetPath(id);var imp=AssetImporter.GetAtPath(p) as TextureImporter;if(imp==null)continue;
                if(imp.textureCompression==TextureImporterCompression.Uncompressed&&!imp.mipmapEnabled&&imp.npotScale==TextureImporterNPOTScale.None)continue;
                imp.textureCompression=TextureImporterCompression.Uncompressed;imp.mipmapEnabled=false;imp.alphaIsTransparency=true;imp.npotScale=TextureImporterNPOTScale.None;imp.wrapMode=TextureWrapMode.Clamp;imp.SaveAndReimport();
            }
            Directory.CreateDirectory("Assets/Scenes");var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            var main=new GameObject("City");main.tag="MainCamera";main.AddComponent<Camera>();main.AddComponent<AegeanGame>();
            const string scenePath="Assets/Scenes/Aegean.unity";EditorSceneManager.SaveScene(scene,scenePath);
            EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(scenePath,true)};AssetDatabase.SaveAssets();
            Directory.CreateDirectory("Build");
            var report=BuildPipeline.BuildPlayer(new[]{scenePath},"Build/Game.app",BuildTarget.StandaloneOSX,BuildOptions.None);
            if(report.summary.result!=BuildResult.Succeeded){Debug.LogError("Standalone build ended with "+report.summary.result);EditorApplication.Exit(1);return;}
            var launchBuild = new System.Diagnostics.ProcessStartInfo("/bin/sh", "Tools/package_launcher.sh") { UseShellExecute=false };
            using(var process=System.Diagnostics.Process.Start(launchBuild)){process.WaitForExit();if(process.ExitCode!=0)throw new IOException("Could not package the quiet capture launcher.");}
            CaptureBuiltGame();
            Debug.Log("Built Aegean Cities: "+report.summary.totalSize+" bytes");
        }catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
    }
    static void CaptureBuiltGame(){
        string root=Directory.GetParent(Application.dataPath).FullName;
        string output=Path.Combine(root,"shots","now.png");
        Directory.CreateDirectory(Path.GetDirectoryName(output));
        if(File.Exists(output))File.Delete(output);
        var start=new System.Diagnostics.ProcessStartInfo {
            FileName=Path.Combine(root,"Build","Game.app","Contents","MacOS","Aegean Cities"),UseShellExecute=false,
            Arguments="-screen-fullscreen 0 -screen-width 1920 -screen-height 1080 --screenshot "+"\""+output+"\" -logFile \""+Path.Combine(root,"Logs","player-capture.log")+"\""
        };
        using(var player=System.Diagnostics.Process.Start(start)){
            if(!player.WaitForExit(60000)){player.Kill();throw new IOException("The background screenshot did not finish.");}
            if(player.ExitCode!=0||!File.Exists(output)||new FileInfo(output).Length<1024)throw new IOException("The standalone player did not produce the requested screenshot.");
        }
    }
}
