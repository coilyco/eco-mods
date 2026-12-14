// Headless twin of ModKit > Build Current Bundle (ModExporter.BuildSceneBundle in
// Assets/EcoModKit/Scripts/Editor/ModKitTools.cs). That entry point cannot be called
// from -executeMethod: it asks for the output path through SaveFilePanel and reports
// errors through DisplayDialog, both of which return empty under -batchmode, so it
// would exit 0 having built nothing. The steps below mirror it one for one, so keep
// them in step when EcoModKit is re-vendored. Walkthrough: docs/agent-bundle-build.md.

using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class AgentBundleBuild
{
    // Unity -batchmode -quit -projectPath unity -executeMethod AgentBundleBuild.BuildFromCommandLine
    //   -scene Assets/Scenes/X.unity -out Builds/Mods/UserCode/<Mod>/Assets/<Name>.unity3d [-target StandaloneWindows64]
    public static void BuildFromCommandLine()
    {
        try
        {
            var args = Environment.GetCommandLineArgs();
            var scene = Arg(args, "-scene");
            var output = Arg(args, "-out");
            var targetName = Arg(args, "-target", required: false);
            var target = EditorUserBuildSettings.activeBuildTarget;
            if (!string.IsNullOrEmpty(targetName))
                target = (BuildTarget)Enum.Parse(typeof(BuildTarget), targetName);

            BuildBundle(scene, output, target);
            EditorApplication.Exit(0);
        }
        catch (Exception e)
        {
            Debug.LogError("AgentBundleBuild failed: " + e);
            EditorApplication.Exit(1);
        }
    }

    public static void BuildBundle(string scenePath, string outputPath, BuildTarget target)
    {
        if (!File.Exists(scenePath))
            throw new FileNotFoundException("scene not found under the project", scenePath);

        PlayerSettings.stripUnusedMeshComponents = false;

        var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
        var importer = AssetImporter.GetAtPath(scene.path);
        if (importer == null || importer.assetPath == string.Empty)
            throw new InvalidOperationException("no importer for " + scenePath);

        var activeState = new Dictionary<string, bool>();
        foreach (var root in scene.GetRootGameObjects())
        {
            activeState[root.name] = root.activeSelf;
            root.SetActive(false);
        }

        var bundleName = Path.GetFileNameWithoutExtension(outputPath).ToLower();
        importer.SetAssetBundleNameAndVariant(bundleName, string.Empty);

        var timer = System.Diagnostics.Stopwatch.StartNew();
        Directory.CreateDirectory("AssetBundles");
        var manifest = BuildPipeline.BuildAssetBundles("AssetBundles", BuildAssetBundleOptions.ChunkBasedCompression, target);
        if (manifest == null)
            throw new InvalidOperationException("BuildAssetBundles returned no manifest");

        var copied = false;
        foreach (var f in manifest.GetAllAssetBundles())
        {
            if (f != bundleName)
                continue;
            var dir = Path.GetDirectoryName(Path.GetFullPath(outputPath));
            Directory.CreateDirectory(dir);
            File.Copy(Path.Combine("AssetBundles", f), outputPath, true);
            copied = true;
        }

        foreach (var root in scene.GetRootGameObjects())
            if (activeState.ContainsKey(root.name))
                root.SetActive(activeState[root.name]);

        if (!copied)
            throw new InvalidOperationException("manifest has no bundle named " + bundleName);
        Debug.Log(string.Format("AgentBundleBuild: {0} -> {1} for {2} in {3:0.00}s", scenePath, outputPath, target, timer.ElapsedMilliseconds / 1000.0));
    }

    private static string Arg(string[] args, string name, bool required = true)
    {
        var i = Array.IndexOf(args, name);
        if (i >= 0 && i + 1 < args.Length)
            return args[i + 1];
        if (required)
            throw new ArgumentException("missing " + name);
        return null;
    }
}
