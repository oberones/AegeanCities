using System;
using System.IO;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public class PackageMechanicsSheet : UnityEditor.Build.BuildPlayerProcessor {
    public override void PrepareForBuild(UnityEditor.Build.BuildPlayerContext context) {
        if (context.BuildPlayerOptions.extraScriptingDefines?.Contains(CraftBuild.CheckDefine) == true) {
            context.AddAdditionalPathToStreamingAssets(Path.GetFullPath("mechanics.json"), "mechanics.json");
        }
    }
}

public static class CraftBuild {
    internal const string CheckDefine = "AEGEAN_BUILD_CHECK";
    const string ScenePath = "Assets/Scenes/Aegean.unity";

    public static void CheckEditorPlay() {
        UnityEditor.SceneManagement.EditorSceneManager.OpenScene(ScenePath);
        EditorApplication.EnterPlaymode();
    }

    [InitializeOnLoadMethod]
    static void VerifyEditorScene() {
        if (!Application.isBatchMode || !Environment.GetCommandLineArgs().Contains("CraftBuild.CheckEditorPlay")) return;
        EditorApplication.update += CheckSimulation;
    }

    static void CheckSimulation() {
        if (!EditorApplication.isPlaying || Time.frameCount < 2) return;
        var game = UnityEngine.Object.FindFirstObjectByType<AegeanGame>();
        if (game == null || game.sim == null) return;
        EditorApplication.update -= CheckSimulation;
        Debug.Log("Aegean scene initialized in Play mode.");
        EditorApplication.Exit(0);
    }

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
        Review();
        CampaignCatalogue.Current.Validate();
    }

#if UNITY_EDITOR_OSX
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
            FinishMac("release", "Release/Aegean Cities.app");
            BuildPlayer(BuildTarget.StandaloneOSX, "Build/Game.app", new[] { CheckDefine });
            Run("/bin/sh", "Tools/package_launcher.sh");
            FinishMac("checks", "Build/Game.app");
            CaptureBuiltGame();
        }catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
    }
#endif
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
            options = BuildOptions.DetailedBuildReport | BuildOptions.CleanBuildCache,
            extraScriptingDefines = defines
        });
        if (report.summary.result != BuildResult.Succeeded)
            throw new IOException(path + " build ended with " + report.summary.result);
        string platform = target == BuildTarget.StandaloneOSX ? "macos" : "windows";
        string flavor = defines.Contains(CheckDefine) ? "checks" : "release";
        WriteEvidence(report, path, platform, flavor);
        Debug.Log("Built " + path + " (" + report.summary.totalSize + " bytes)");
    }
    [Serializable] class BuiltFile { public string path, role, sha256; }
    [Serializable] class Contribution { public string path, guid, objectId, type; public ulong bytes, offset; }
    [Serializable] class PackedFile { public string name; public Contribution[] objects; }
    [Serializable] class Evidence {
        public string buildId, platform, flavor, editor, manifestSha256, sheetSha256;
        public string[] dependencies;
        public BuiltFile[] files;
        public PackedFile[] packed;
    }

    static string EvidencePath(string platform, string flavor) =>
        Path.Combine("Logs", "standalone", "packages", platform + "-" + flavor);

    static string HashFile(string path) {
        using (var sha = SHA256.Create())
        using (var stream = File.OpenRead(path))
            return BitConverter.ToString(sha.ComputeHash(stream)).Replace("-", "").ToLowerInvariant();
    }

    static void Run(string command, params string[] args) {
        // Only file paths and fixed switches are passed. Use forward slashes on Windows.
        string Quote(string value) => "\"" + value.Replace(Path.DirectorySeparatorChar, '/').Replace("\"", "\\\"") + "\"";
        var start = new System.Diagnostics.ProcessStartInfo(command, string.Join(" ", args.Select(Quote))) {
            UseShellExecute = false, RedirectStandardError = false
        };
        using (var process = System.Diagnostics.Process.Start(start)) {
            process.WaitForExit();
            if (process.ExitCode != 0) throw new IOException(command + " failed (" + process.ExitCode + "). See the build log.");
        }
    }

    static void Review(params string[] args) {
        Run(Environment.GetEnvironmentVariable("PYTHON") ?? "python3",
            new[] { "Tools/check_content.py" }.Concat(args).ToArray());
    }

    static void WriteEvidence(BuildReport report, string player, string platform, string flavor) {
        string output = Path.GetFullPath(platform == "macos" ? player : Path.GetDirectoryName(player)) + Path.DirectorySeparatorChar;
        var inputs = AssetDatabase.FindAssets("", new[] { "Assets/Resources" })
            .Select(AssetDatabase.GUIDToAssetPath).Where(path => !AssetDatabase.IsValidFolder(path))
            .Concat(new[] { ScenePath, "Assets/Generated/AegeanIcon.png" }).ToArray();
        var files = new List<BuiltFile>();
        foreach (var file in report.GetFiles()) {
            string full = Path.GetFullPath(file.path);
            if (!full.StartsWith(output, Application.platform == RuntimePlatform.WindowsEditor ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal) || !File.Exists(full)) continue;
            files.Add(new BuiltFile { path = full.Substring(output.Length).Replace('\\', '/'), role = file.role, sha256 = HashFile(full) });
        }
        var evidence = new Evidence {
            buildId = report.summary.guid.ToString(), platform = platform, flavor = flavor,
            editor = Application.unityVersion, manifestSha256 = HashFile("content-manifest.json"),
            sheetSha256 = HashFile("mechanics.json"),
            dependencies = AssetDatabase.GetDependencies(inputs, true).OrderBy(p => p).ToArray(),
            files = files.OrderBy(f => f.path).ToArray(),
            packed = report.packedAssets.Select(pack => new PackedFile {
                name = pack.shortPath.Replace('\\', '/'),
                objects = pack.contents.Select(entry => new Contribution {
                    path = entry.sourceAssetPath, guid = entry.sourceAssetGUID.ToString(), objectId = entry.id.ToString(),
                    type = entry.type?.FullName, bytes = (ulong)entry.packedSize, offset = (ulong)entry.offset
                }).ToArray()
            }).ToArray()
        };
        string directory = EvidencePath(platform, flavor);
        Directory.CreateDirectory(directory);
        string receipt = Path.Combine(directory, "unity.json");
        File.WriteAllText(receipt, JsonUtility.ToJson(evidence));
        Review("--prepare", receipt, "--editor", EditorApplication.applicationPath);
    }

    static void FinishMac(string flavor, string bundle) {
        string receipt = Path.Combine(EvidencePath("macos", flavor), "expected.json");
        Review("--install-docs", receipt, "--destination", Path.GetDirectoryName(bundle));
        Review("--reconcile", receipt, "--artifact", bundle);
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
