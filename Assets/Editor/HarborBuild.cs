using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

public static class HarborBuild
{
    const string Scene = "Assets/Scenes/Harbor.unity";
    [MenuItem("Canavar Limanı/Prepare Android")]
    public static void Prepare()
    {
        PlayerSettings.companyName = "Monster Games";
        PlayerSettings.productName = "Canavar Limanı";
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.monstergames.monsterharbor");
        PlayerSettings.bundleVersion = "0.1.2";
        PlayerSettings.Android.bundleVersionCode = 3;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
        PlayerSettings.Android.targetSdkVersion = (AndroidSdkVersions)36;
        PlayerSettings.Android.useCustomKeystore = false;
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.SetIl2CppCompilerConfiguration(NamedBuildTarget.Android, Il2CppCompilerConfiguration.Debug);
        PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android,false);
        PlayerSettings.SetGraphicsAPIs(BuildTarget.Android,new[]{GraphicsDeviceType.OpenGLES3});
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
        PlayerSettings.SplashScreen.show=false;
        HarborIcon.Apply();
        if (!File.Exists(Scene))
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            EditorSceneManager.SaveScene(scene,Scene);
        }
        EditorBuildSettings.scenes = new[]{new EditorBuildSettingsScene(Scene,true)};
        AssetDatabase.SaveAssets();
    }
    public static void Export()
    {
        Prepare();
        HarborBoard.Verify(File.ReadAllLines("Assets/Resources/HarborLevels.txt"));
        EditorUserBuildSettings.buildAppBundle = false;
        EditorUserBuildSettings.exportAsGoogleAndroidProject = true;
        var output=Path.GetFullPath("../Builds/HarborAndroid");
        var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions {
            scenes=new[]{Scene}, locationPathName=output, target=BuildTarget.Android,
            options=BuildOptions.AcceptExternalModificationsToPlayer
        });
        if(report.summary.result!=BuildResult.Succeeded) throw new Exception("Android export failed");
        Debug.Log("Canavar Limanı export OK: "+output);
    }
}
