using UnityEngine;

namespace F1Sim.Track
{
    public sealed class TrackDefinition : MonoBehaviour
    {
        public string TrackName = "Circuito Ficticio";
        public Transform[] Waypoints;
        public float WaypointSpacing = 12f;
        public float LapLengthMeters;
        public int SectorCount = 3;

        private void OnValidate()
        {
            if (Waypoints == null || Waypoints.Length < 2)
            {
                return;
            }

            float length = 0f;
            for (int i = 0; i < Waypoints.Length; i++)
            {
                if (Waypoints[i] == null)
                {
                    return;
                }

                length += Vector3.Distance(Waypoints[i].position, Waypoints[(i + 1) % Waypoints.Length].position);
            }

            LapLengthMeters = length;
        }
    }
}
