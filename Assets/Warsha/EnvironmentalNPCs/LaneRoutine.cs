using UnityEngine;

namespace Warsha.EnvironmentArt
{
    // Authored waypoints are in scene coordinates. These actors have no gameplay colliders.
    public sealed class LaneRoutine : MonoBehaviour
    {
        public Vector3[] stops;
        public float speed = 1;
        public float pause = 2;
        public float offset;
        public float bob = .02f;
        public float heading;
        public enum Action { Travel, Sway, Steam, Turn, Spin }
        public Action action;
        Vector3 origin, position;
        Quaternion rotation;
        float wait;
        int next;

        void Awake()
        {
            origin = position = transform.localPosition;
            rotation = transform.localRotation;
            wait = offset;
        }

        void Update()
        {
            float t = Time.time * speed + offset;
            switch (action)
            {
                case Action.Spin:
                    transform.localRotation = rotation * Quaternion.Euler(0,0,t*490f);
                    return;
                case Action.Sway:
                    transform.localRotation = rotation * Quaternion.Euler(0,0,Mathf.Sin(t)*bob);
                    return;
                case Action.Turn:
                    transform.localRotation = rotation * Quaternion.Euler(0,Mathf.Sin(t)*bob,0);
                    return;
                case Action.Steam:
                    float u = Mathf.Repeat(t,1);
                    transform.localPosition = origin + new Vector3(.045f*Mathf.Sin(t*6),bob*u,0);
                    transform.localScale = Vector3.one * Mathf.Sin(u*Mathf.PI);
                    return;
            }
            if (stops == null || stops.Length == 0) return;
            wait -= Time.deltaTime;
            Vector3 delta = stops[next] - position;
            if (wait <= 0 && delta.sqrMagnitude < .001f)
            {
                wait = pause;
                next = (next+1)%stops.Length;
            }
            if (wait > 0)
            {
                transform.localPosition = position;
                return;
            }
            position = Vector3.MoveTowards(position, stops[next], speed*Time.deltaTime);
            transform.localPosition = position + Vector3.up*(Mathf.Abs(Mathf.Sin(t*5))*bob);
            if (delta.sqrMagnitude > .001f)
                transform.localRotation = Quaternion.RotateTowards(transform.localRotation,
                    Quaternion.LookRotation(delta)*Quaternion.Euler(0,heading,0),320*Time.deltaTime);
        }
    }
}
