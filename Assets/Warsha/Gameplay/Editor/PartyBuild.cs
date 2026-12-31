using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
public static class PartyBuild{
    [MenuItem("Warsha/Build integrated Windows game")]
    public static void Make(){
        const string scene="Assets/Warsha/Scenes/Gameplay.unity";
        if(!System.IO.File.Exists(scene)){
            var s=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            var root=new GameObject("Gameplay anchors");
            var a=new GameObject("Anchor_Spawn").AddComponent<CafeAnchor>();
            a.transform.parent=root.transform;a.kind=CafeAnchor.Kind.PlayerSpawnPoint;
            var original=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Warsha/Characters/PlayerVisual.prefab");
            EditorSceneManager.SaveScene(s,scene);
            var originalScene=EditorSceneManager.OpenScene("Assets/Ahwa2006.unity");
            var player=Object.FindAnyObjectByType<Cafe>();
            if(!original)PrefabUtility.SaveAsPrefabAsset(player.hero.gameObject,"Assets/Warsha/Characters/PlayerVisual.prefab");
            a=null;
            Vector3 pos=player.transform.position;
            EditorSceneManager.OpenScene(scene);
            Object.FindAnyObjectByType<CafeAnchor>().transform.position=pos;
            EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
        }
        var r=BuildPipeline.BuildPlayer(new[]{"Assets/Ahwa2006.unity",scene,"Assets/Warsha/Scenes/Environment.unity"},"BuildPhase3Integrated/Warsha.exe",BuildTarget.StandaloneWindows64,BuildOptions.None);
        if(r.summary.result!=BuildResult.Succeeded)throw new System.Exception("Build failed");
    }
}
