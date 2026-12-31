using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Warsha.EnvironmentArt
{
    public static class NeighborhoodBuild
    {
        [MenuItem("Warsha/Build Windows neighborhood preview")]
        public static void Make()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode || BuildPipeline.isBuildingPlayer)
                throw new System.InvalidOperationException("Finish Play Mode or the current build first.");
            var result=BuildPipeline.BuildPlayer(new BuildPlayerOptions {
                scenes=new[]{ EnvironmentPreview.Reference, EnvironmentPreview.Overlay },
                target=BuildTarget.StandaloneWindows64,
                locationPathName=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-phase4Preview")>=0 ? "BuildPhase4BPreview/Warsha.exe" : "BuildNeighborhood/Warsha.exe",
                extraScriptingDefines=new[]{"WARSHA_NEIGHBORHOOD"}
            });
            if(result.summary.result!=BuildResult.Succeeded)
                throw new System.Exception(result.summary.result.ToString());
            Debug.Log("Neighborhood Windows build complete");
        }
    }
}
