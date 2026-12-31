#if WARSHA_NEIGHBORHOOD && !UNITY_EDITOR
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Warsha.EnvironmentArt
{
    // Only the explicit neighborhood export compiles this entry point.
    public static class NeighborhoodPlayer
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Start()
        {
            if(SceneManager.GetActiveScene().name!="Ahwa2006" || SceneManager.GetSceneByName("Environment").isLoaded)return;
            var start=Time.realtimeSinceStartupAsDouble;
            SceneManager.LoadSceneAsync("Assets/Warsha/Scenes/Environment.unity",LoadSceneMode.Additive).completed+=_=>{
                Debug.Log($"Neighborhood loaded in {(Time.realtimeSinceStartupAsDouble-start)*1000:F1} ms with {SceneManager.GetSceneByName("Environment").rootCount} roots");
            };
        }
    }
}
#endif
