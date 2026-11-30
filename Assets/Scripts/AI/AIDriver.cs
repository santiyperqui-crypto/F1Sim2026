using F1Sim.Car;
using F1Sim.Track;
using UnityEngine;

namespace F1Sim.AI
{
    [RequireComponent(typeof(CarController))]
    public sealed class AIDriver : MonoBehaviour
    {
        [SerializeField] private TrackDefinition track;
        [SerializeField] private float lookAhead = 18f;
        [SerializeField] private float aggression = 0.92f;
        [SerializeField] private float skill = 0.9f;

        private CarController car;
        private int targetIndex;

        private void Awake()
        {
            car = GetComponent<CarController>();
        }

        private void Update()
        {
            if (track == null || track.Waypoints == null || track.Waypoints.Length < 2)
            {
                return;
            }

            Vector3 position = transform.position;
            float bestDistance = float.MaxValue;
            int nearest = targetIndex;

            for (int i = 0; i < track.Waypoints.Length; i++)
            {
                float distance = (track.Waypoints[i].position - position).sqrMagnitude;
                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    nearest = i;
                }
            }

            targetIndex = nearest;
            int stepsAhead = Mathf.Max(1, Mathf.RoundToInt(lookAhead / Mathf.Max(1f, track.WaypointSpacing)));
            int ahead = (targetIndex + stepsAhead) % track.Waypoints.Length;
            Vector3 target = track.Waypoints[ahead].position;
            Vector3 toTarget = transform.InverseTransformPoint(target);
            float steer = Mathf.Clamp(toTarget.x / Mathf.Max(4f, toTarget.z) * 1.5f * skill, -1f, 1f);
            float cornerSeverity = Mathf.Abs(steer);
            float targetSpeedKph = Mathf.Lerp(car.Setup.MaxSpeedKph, 85f, cornerSeverity) * aggression;
            float throttle = car.SpeedKph < targetSpeedKph ? 1f : 0f;
            float brake = car.SpeedKph > targetSpeedKph + 12f ? Mathf.Clamp01((car.SpeedKph - targetSpeedKph) / 60f) : 0f;

            car.SetInput(new CarInputFrame
            {
                Throttle = throttle,
                Brake = brake,
                Steer = steer,
                Drs = cornerSeverity < 0.12f && car.SpeedKph > 180f,
                DeployErs = throttle > 0.5f && cornerSeverity < 0.25f && car.Ers.Charge01 > 0.2f
            });
        }
    }
}
