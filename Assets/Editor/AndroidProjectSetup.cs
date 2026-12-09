using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;
using UnityEngine.Rendering;

// Aplica automaticamente los ajustes de Android al abrir el proyecto (tambien en compilaciones por consola/CI).
[InitializeOnLoad]
public static class AndroidProjectSetup
{
	static AndroidProjectSetup()
	{
		Apply();
	}

	public static void Apply()
	{
		try
		{
			PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.larp.grrmondays");
			PlayerSettings.bundleVersion = "1.5";
			PlayerSettings.Android.bundleVersionCode = 15;
			PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
			PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
			PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel24;
			PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.Android, ManagedStrippingLevel.Low);
			PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
			PlayerSettings.allowedAutorotateToPortrait = false;
			PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
			PlayerSettings.allowedAutorotateToLandscapeLeft = true;
			PlayerSettings.allowedAutorotateToLandscapeRight = true;
			PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
			PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new GraphicsDeviceType[1] { GraphicsDeviceType.OpenGLES3 });
			EditorUserBuildSettings.androidBuildSubtarget = MobileTextureSubtarget.ASTC;
			EditorUserBuildSettings.buildAppBundle = false;
		}
		catch (System.Exception e)
		{
			Debug.LogWarning("AndroidProjectSetup: " + e.Message);
		}
	}

	[MenuItem("GRR Mondays/Compilar APK de Android")]
	public static void BuildApk()
	{
		Apply();
		EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
		string[] scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
		BuildPlayerOptions options = new BuildPlayerOptions();
		options.scenes = scenes;
		options.locationPathName = "Build/GRRMONDAYS.apk";
		options.target = BuildTarget.Android;
		options.options = BuildOptions.None;
		BuildPipeline.BuildPlayer(options);
	}
}
