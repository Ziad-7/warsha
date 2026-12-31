using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

internal static class SceneGate {
    static readonly Dictionary<string,Action> pending = new Dictionary<string,Action>();
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Reset() => pending.Clear();

    public static void Ensure(string name, Action ready) {
        if (pending.ContainsKey(name)) { pending[name] += ready; return; }
        if (SceneManager.GetSceneByName(name).isLoaded) { ready(); return; }
        if (!Application.CanStreamedLevelBeLoaded(name)) return;
        pending.Add(name,ready);
        try {
            SceneManager.LoadSceneAsync(name,LoadSceneMode.Additive).completed += _ => {
                var callbacks = pending[name];
                pending.Remove(name);
                Debug.Log($"Loaded {name} once, active={SceneManager.GetActiveScene().name}, cameras={Camera.allCamerasCount}, listeners={UnityEngine.Object.FindObjectsByType<AudioListener>().Length}");
                callbacks();
            };
        } catch { pending.Remove(name); throw; }
    }
}
