using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public class PackageMechanicsSheet : UnityEditor.Build.BuildPlayerProcessor {
    public override void PrepareForBuild(UnityEditor.Build.BuildPlayerContext context) {
        if (context.BuildPlayerOptions.extraScriptingDefines?.Contains(CraftBuild.CheckDefine) == true) {
            context.AddAdditionalPathToStreamingAssets(Path.GetFullPath("mechanics.json"), "mechanics.json");
            foreach (string name in new[] { "greek-v1.json", "greek-v1-won.json" })
                context.AddAdditionalPathToStreamingAssets(Path.GetFullPath("Assets/BuildChecks/Fixtures/" + name), "Fixtures/" + name);
        }
    }
}

public static class CraftBuild {
    internal const string CheckDefine = "AEGEAN_BUILD_CHECK";
    const string ScenePath = "Assets/Scenes/Aegean.unity";

    static void ConfigurePlayer() {
        PlayerSettings.productName="Aegean Cities";PlayerSettings.companyName="Coastal Workshop";PlayerSettings.bundleVersion="1.0";
        PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Standalone,"local.coastal.aegeancities");
        PlayerSettings.defaultScreenWidth=1600;PlayerSettings.defaultScreenHeight=960;PlayerSettings.fullScreenMode=FullScreenMode.Windowed;
        PlayerSettings.resizableWindow=true;PlayerSettings.runInBackground=true;PlayerSettings.colorSpace=ColorSpace.Gamma;
        PlayerSettings.macRetinaSupport=true;
        var icon=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Generated/AegeanIcon.png");
        if(icon==null)throw new IOException("Missing Aegean Cities application icon.");
        var target=UnityEditor.Build.NamedBuildTarget.Standalone;
        int iconSizes=PlayerSettings.GetIconSizes(target,IconKind.Application).Length;
        PlayerSettings.SetIcons(target,Enumerable.Repeat(icon,iconSizes).ToArray(),IconKind.Application);
        QualitySettings.antiAliasing=4;QualitySettings.vSyncCount=0;
        foreach(var id in AssetDatabase.FindAssets("t:Texture2D",new[]{"Assets/Resources"})){
            string p=AssetDatabase.GUIDToAssetPath(id);var imp=AssetImporter.GetAtPath(p) as TextureImporter;if(imp==null)continue;
            if(imp.textureCompression==TextureImporterCompression.Uncompressed&&!imp.mipmapEnabled&&imp.npotScale==TextureImporterNPOTScale.None)continue;
            imp.textureCompression=TextureImporterCompression.Uncompressed;imp.mipmapEnabled=false;imp.alphaIsTransparency=true;imp.npotScale=TextureImporterNPOTScale.None;imp.wrapMode=TextureWrapMode.Clamp;imp.SaveAndReimport();
        }
        AssetDatabase.SaveAssets();
    }

    public static void Build(){
        try{
            ConfigurePlayer();
            var editorArchitecture = UnityEditor.OSXStandalone.UserBuildSettings.architecture;
            try {
                UnityEditor.OSXStandalone.UserBuildSettings.architecture = UnityEditor.Build.OSArchitecture.x64ARM64;
                BuildPlayer(BuildTarget.StandaloneOSX, "Release/Aegean Cities.app", Array.Empty<string>());
            } finally {
                UnityEditor.OSXStandalone.UserBuildSettings.architecture = editorArchitecture;
            }
            VerifyReleaseLaunch();
            File.Copy("README.md","Release/Player Guide.md",true);
            BuildPlayer(BuildTarget.StandaloneOSX, "Build/Game.app", new[] { CheckDefine });
            var launchBuild = new System.Diagnostics.ProcessStartInfo("/bin/sh", "Tools/package_launcher.sh") { UseShellExecute=false };
            using(var process=System.Diagnostics.Process.Start(launchBuild)){process.WaitForExit();if(process.ExitCode!=0)throw new IOException("Could not package the quiet capture launcher.");}
            CaptureBuiltGame();
        }catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
    }
#if UNITY_STANDALONE_WIN
    public static void BuildWindows() {
        try {
            ConfigurePlayer();
            var target = UnityEditor.Build.NamedBuildTarget.Standalone;
            var backend = PlayerSettings.GetScriptingBackend(target);
            var architecture = UnityEditor.WindowsStandalone.UserBuildSettings.architecture;
            string output = Environment.GetEnvironmentVariable("AEGEAN_WINDOWS_BUILD_DIR") ?? "Build/Windows-x64";
            try {
                UnityEditor.WindowsStandalone.UserBuildSettings.architecture = UnityEditor.Build.OSArchitecture.x64;
                if (backend != ScriptingImplementation.Mono2x)
                    PlayerSettings.SetScriptingBackend(target, ScriptingImplementation.Mono2x);
                BuildPlayer(BuildTarget.StandaloneWindows64, Path.Combine(output,"Release","Aegean Cities.exe"), Array.Empty<string>());
                BuildPlayer(BuildTarget.StandaloneWindows64, Path.Combine(output,"Checks","Aegean Cities.exe"), new[] { CheckDefine });
            } finally {
                UnityEditor.WindowsStandalone.UserBuildSettings.architecture = architecture;
                if (backend != ScriptingImplementation.Mono2x)
                    PlayerSettings.SetScriptingBackend(target, backend);
            }
        } catch (Exception e) {
            Debug.LogException(e);
            EditorApplication.Exit(1);
        }
    }
#endif

    static void BuildPlayer(BuildTarget target, string path, string[] defines) {
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions {
            scenes = new[] { ScenePath },
            locationPathName = path,
            target = target,
            options = BuildOptions.None,
            extraScriptingDefines = defines
        });
        if (report.summary.result != BuildResult.Succeeded)
            throw new IOException(path + " build ended with " + report.summary.result);
        Debug.Log("Built " + path + " (" + report.summary.totalSize + " bytes)");
    }
    static void VerifyReleaseLaunch() {
        string log = Path.GetFullPath("Logs/release-launch.log");
        Directory.CreateDirectory(Path.GetDirectoryName(log));
        File.Delete(log);
        var start = new System.Diagnostics.ProcessStartInfo {
            FileName = Path.GetFullPath("Release/Aegean Cities.app/Contents/MacOS/Aegean Cities"),
            Arguments = "-batchmode -logFile \"" + log + "\"",
            UseShellExecute = false
        };
        using (var player = System.Diagnostics.Process.Start(start)) {
            try {
                var timer = System.Diagnostics.Stopwatch.StartNew();
                while (!player.WaitForExit(250) && timer.ElapsedMilliseconds < 30000) {
                    if (!File.Exists(log) || !File.ReadAllText(log).Contains("UnloadTime:")) continue;
                    // Let the first scene run so startup exceptions also reach the player log.
                    if (player.WaitForExit(2500)) break;
                    string output = File.ReadAllText(log);
                    if (output.Contains("Exception:") || output.Contains("Error:"))
                        throw new IOException("Release player reported an error. See " + log);
                    return;
                }
                throw new IOException("Release player did not reach the opening city. See " + log);
            } finally {
                if (!player.HasExited) { player.Kill(); player.WaitForExit(); }
            }
        }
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
