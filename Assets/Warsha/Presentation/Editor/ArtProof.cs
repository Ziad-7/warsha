using UnityEditor;
using UnityEditor.Build.Reporting;
public static class ArtProof {
    public static void Exports(){PartyBuild.Make();Warsha.EnvironmentArt.NeighborhoodBuild.Make();}
    public static void Dress(){Quarter.DressSaved();Build();}
    [MenuItem("Warsha/Art review/Build Phase 4A")]
    public static void Build(){
        var scenes=EditorBuildSettingsScene.GetActiveSceneList(EditorBuildSettings.scenes);
        var report=BuildPipeline.BuildPlayer(scenes,"BuildPhase4A/Warsha.exe",BuildTarget.StandaloneWindows64,BuildOptions.None);
        if(report.summary.result!=BuildResult.Succeeded)throw new System.Exception("Art build failed");
    }
}
