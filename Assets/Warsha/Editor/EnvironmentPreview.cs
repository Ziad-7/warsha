using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Warsha.EnvironmentArt
{
    public static class EnvironmentPreview
    {
        public const string Reference = "Assets/Ahwa2006.unity";
        public const string Overlay = "Assets/Warsha/Scenes/Environment.unity";

        [MenuItem("Warsha/Open neighborhood preview")]
        public static void Open()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            var reference = SceneManager.GetSceneByPath(Reference);
            if (!reference.isLoaded)
            {
                if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
                reference = EditorSceneManager.OpenScene(Reference, OpenSceneMode.Single);
            }
            if (!SceneManager.GetSceneByPath(Overlay).isLoaded)
                EditorSceneManager.OpenScene(Overlay, OpenSceneMode.Additive);
            SceneManager.SetActiveScene(reference);
        }

        [MenuItem("Warsha/Validate neighborhood preview")]
        public static void Validate()
        {
            var scene = SceneManager.GetSceneByPath(Overlay);
            if (!scene.isLoaded || SceneManager.GetActiveScene().path != Reference)
                throw new System.InvalidOperationException("Open the neighborhood preview first.");
            int stations = 0;
            foreach (var root in scene.GetRootGameObjects())
            {
                foreach (var t in root.GetComponentsInChildren<Transform>(true))
                {
                    if (GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject) != 0 ||
                        t.GetComponent<Camera>() || t.GetComponent<AudioListener>() || t.GetComponent<CharacterController>())
                        throw new System.InvalidOperationException("Check components on " + t.name);
                    if (t.TryGetComponent<MeshFilter>(out var filter) && !filter.sharedMesh)
                        throw new System.InvalidOperationException("Missing mesh on " + t.name);
                    if (t.TryGetComponent<Renderer>(out var renderer))
                        foreach (var material in renderer.sharedMaterials)
                            if (!material || !material.shader || !material.shader.isSupported)
                                throw new System.InvalidOperationException("Invalid material on " + t.name);
                    if (t.TryGetComponent<AudioSource>(out var audio) && !audio.clip)
                        throw new System.InvalidOperationException("Missing clip on " + t.name);
                }
                if (root.name != "CyberStation") continue;
                stations++;
                foreach (var anchor in new[]{"Seat","Monitor","MonitorCamera","Keyboard","Mouse","Interact"})
                    if (!root.transform.Find("Anchor_" + anchor))
                        throw new System.InvalidOperationException("Missing PC anchor " + anchor);
            }
            if (stations != 10) throw new System.InvalidOperationException("Expected 10 PC stations.");
            Debug.Log($"Neighborhood preview verified {scene.rootCount} roots and {stations} PC stations.");
        }
    }
}
