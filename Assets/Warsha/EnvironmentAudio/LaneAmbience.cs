using UnityEngine;

namespace Warsha.EnvironmentArt
{
    [RequireComponent(typeof(AudioSource))]
    public sealed class LaneAmbience : MonoBehaviour
    {
        AudioSource emitter;
        float gain;
        float next;
        void Awake()
        {
            emitter = GetComponent<AudioSource>();
            gain = emitter.volume;
        }

        void Update()
        {
            if (Time.unscaledTime < next) return;
            next = Time.unscaledTime + .2f;
            emitter.volume = gain * NeighborhoodAudio.Level(NeighborhoodAudio.Bus.Environment);
        }
    }
}
