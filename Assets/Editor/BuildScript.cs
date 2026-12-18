using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class BuildScript
{
    private const string OutputPath = "Builds/macOS/GroupProject.app";

    [MenuItem("Build/Build macOS")]
    public static void BuildMacOS()
    {
        BuildReport report = Build();
        if (report.summary.result != BuildResult.Succeeded)
            Debug.LogError($"macOS build failed: {report.summary.result}");
    }

    public static void BuildMacOSBatch()
    {
        BuildReport report = Build();
        if (report.summary.result != BuildResult.Succeeded)
        {
            Debug.LogError($"macOS build failed: {report.summary.result}");
            EditorApplication.Exit(1);
        }

        EditorApplication.Exit(0);
    }

    private static BuildReport Build()
    {
        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = EditorBuildSettings.scenes
                .Where(scene => scene.enabled)
                .Select(scene => scene.path)
                .ToArray(),
            locationPathName = OutputPath,
            target = BuildTarget.StandaloneOSX,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result == BuildResult.Succeeded)
            Debug.Log($"macOS build created at {OutputPath}");
        return report;
    }
}
