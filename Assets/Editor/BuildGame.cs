using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

// Windows (Mono) build of the Granny 2 Enhanced decompile.
//   Unity.exe -batchmode -quit -projectPath <project> -executeMethod BuildGame.BuildWindows -logFile <log>
public static class BuildGame
{
	public const string OutputDir = "../../Build/Granny2EnhancedDecompile";
	public const string ExeName = "Granny 2 Enhanced Decompile.exe";
	public const string AndroidOutputDir = "../../Build/Granny2EnhancedDecompile_Android";
	public const string ApkName = "Granny2EnhancedDecompile.apk";

	private static readonly string[] BuildScenes =
	{
		"Assets/1_Scenes/Menu.unity",
		"Assets/1_Scenes/Scene.unity",
		"Assets/1_Scenes/EndScene.unity"
	};

	[MenuItem("Tools/G2E Restoration/Build Windows Game")]
	public static void BuildWindows()
	{
		ApplyPlayerSettings();
		var scenes = BuildScenes;
		Directory.CreateDirectory(OutputDir);
		var options = new BuildPlayerOptions
		{
			scenes = scenes,
			locationPathName = Path.Combine(OutputDir, ExeName),
			target = BuildTarget.StandaloneWindows64,
			options = BuildOptions.None,
		};
		BuildReport report = BuildPipeline.BuildPlayer(options);
		Debug.Log($"[BuildGame] result={report.summary.result} errors={report.summary.totalErrors} size={report.summary.totalSize} time={report.summary.totalTime}");
		if (Application.isBatchMode) EditorApplication.Exit(report.summary.result == BuildResult.Succeeded ? 0 : 1);
	}

	// Mono backend, the original game's icon, and no Unity logo.
	public static void ApplyPlayerSettings()
	{
		PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone, ScriptingImplementation.Mono2x);
		PlayerSettings.resizableWindow = true;
		PlayerSettings.visibleInBackground = true;
		FixDynamicFonts.Run();                          // dynamic TMP fonts lost their atlas in the export
		PlayerSettings.SplashScreen.showUnityLogo = false;
		var icon = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Texture2D/AppIcon.png");   // taken from the original exe
		if (icon)
		{
			PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] { icon }, IconKind.Any);
			var sizes = PlayerSettings.GetIconSizes(NamedBuildTarget.Standalone, IconKind.Any);
			var icons = new Texture2D[sizes.Length];
			for (int i = 0; i < icons.Length; i++) icons[i] = icon;
			PlayerSettings.SetIcons(NamedBuildTarget.Standalone, icons, IconKind.Any);
		}
		else Debug.LogWarning("[BuildGame] AppIcon.png not found; exe keeps the default icon");
		AssetDatabase.SaveAssets();
	}

	[MenuItem("Tools/G2E Restoration/Build Android APK")]
	public static void BuildAndroid()
	{
		ApplyAndroidPlayerSettings();
		Directory.CreateDirectory(AndroidOutputDir);
		EditorUserBuildSettings.buildAppBundle = false;
		var options = new BuildPlayerOptions
		{
			scenes = BuildScenes,
			locationPathName = Path.Combine(AndroidOutputDir, ApkName),
			target = BuildTarget.Android,
			options = BuildOptions.None,
		};
		BuildReport report = BuildPipeline.BuildPlayer(options);
		Debug.Log($"[BuildGame] Android result={report.summary.result} errors={report.summary.totalErrors} size={report.summary.totalSize} time={report.summary.totalTime}");
		if (Application.isBatchMode) EditorApplication.Exit(report.summary.result == BuildResult.Succeeded ? 0 : 1);
	}

	// Android (IL2CPP ARM64) player settings, preserving Windows settings separately.
	public static void ApplyAndroidPlayerSettings()
	{
		PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
		PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
		PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.OmegaMegaGigalIntel.Granny2Enhanced");
		PlayerSettings.bundleVersion = "1.2.6";
		PlayerSettings.Android.bundleVersionCode = 1;
		PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
		PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;
		PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
		PlayerSettings.allowedAutorotateToPortrait = false;
		PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
		PlayerSettings.allowedAutorotateToLandscapeLeft = true;
		PlayerSettings.allowedAutorotateToLandscapeRight = true;
		FixDynamicFonts.Run();
		PlayerSettings.SplashScreen.showUnityLogo = false;
		var icon = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Texture2D/AppIcon.png");
		if (icon)
		{
			var sizes = PlayerSettings.GetIconSizes(NamedBuildTarget.Android, IconKind.Any);
			var icons = new Texture2D[sizes.Length];
			for (int i = 0; i < icons.Length; i++) icons[i] = icon;
			PlayerSettings.SetIcons(NamedBuildTarget.Android, icons, IconKind.Any);
		}
		else Debug.LogWarning("[BuildGame] AppIcon.png not found; Android build keeps the default icon");
		AssetDatabase.SaveAssets();
	}
}
