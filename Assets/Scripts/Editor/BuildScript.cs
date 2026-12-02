#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

// ساخت APK اندروید؛ هم از منوی ویرایشگر و هم از GitHub Actions (game-ci) فراخوانی می‌شود.
public static class BuildScript
{
    const string MainScene = "Assets/Scenes/Main.unity";
    const string OutputPath = "Builds/Android/RASK.apk";

    [MenuItem("RASK/Build Android APK")]
    public static void BuildAndroid()
    {
        EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.rask.game");
        PlayerSettings.productName = "RASK";
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        EditorUserBuildSettings.buildAppBundle = false;

        var options = new BuildPlayerOptions
        {
            scenes = new[] { MainScene },
            locationPathName = OutputPath,
            target = BuildTarget.Android,
            options = BuildOptions.None
        };
        BuildReport report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result != BuildResult.Succeeded)
        {
            throw new System.Exception("Android build failed: " + report.summary.result);
        }
        Debug.Log("APK built: " + OutputPath);
    }

    // نقطه‌ی ورود برای CI (game-ci)
    public static void BuildAndroidCI()
    {
        BuildAndroid();
    }
}
#endif
