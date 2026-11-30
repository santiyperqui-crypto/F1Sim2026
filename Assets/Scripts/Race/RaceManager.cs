using System;
using System.Collections.Generic;
using F1Sim.Car;
using F1Sim.Track;
using UnityEngine;

namespace F1Sim.Race
{
    public enum SessionType
    {
        Practice,
        Qualifying,
        Race
    }

    [Serializable]
    public sealed class CarProgress
    {
        public CarController Car;
        public int CheckpointIndex = 1;
        public int Lap = 1;
        public float LapStartTime;
        public float LastLap;
        public float BestLap = float.MaxValue;
        public float Distance;

        public CarProgress(CarController car)
        {
            Car = car;
        }
    }

    public sealed class RaceManager : MonoBehaviour
    {
        [SerializeField] private TrackDefinition track;
        [SerializeField] private CarController player;
        [SerializeField] private CarController[] opponents;
        [SerializeField] private SessionType session = SessionType.Race;
        [SerializeField] private int totalLaps = 5;

        private readonly List<CarProgress> entries = new List<CarProgress>();
        private bool started;

        public event Action<CarController> CarFinished;

        public IReadOnlyList<CarProgress> Standings => entries;
        public int TotalLaps => totalLaps;
        public SessionType Session => session;
        public float SessionClock { get; private set; }
        public float BestLapSeconds { get; private set; } = float.MaxValue;
        public int CurrentLap { get; private set; } = 1;
        public int PlayerPosition { get; private set; } = 1;
        public bool IsFinished { get; private set; }

        private void Start()
        {
            StartSession();
        }

        public void StartSession()
        {
            entries.Clear();
            SessionClock = 0f;
            BestLapSeconds = float.MaxValue;
            CurrentLap = 1;
            PlayerPosition = 1;
            IsFinished = false;

            if (player != null)
            {
                entries.Add(new CarProgress(player));
            }

            if (opponents != null)
            {
                foreach (CarController opponent in opponents)
                {
                    if (opponent != null)
                    {
                        entries.Add(new CarProgress(opponent));
                    }
                }
            }

            started = entries.Count > 0 && track != null;
            UpdateStandings();
        }

        private void Update()
        {
            if (!started || IsFinished)
            {
                return;
            }

            SessionClock += Time.deltaTime;
            float radius = Mathf.Max(8f, track.WaypointSpacing * 0.8f);
            float radiusSquared = radius * radius;
            int checkpointCount = track.Waypoints == null ? 0 : track.Waypoints.Length;

            foreach (CarProgress entry in entries)
            {
                if (entry.Car == null || checkpointCount < 2)
                {
                    continue;
                }

                int guard = 0;
                while (guard++ < checkpointCount)
                {
                    Vector3 target = track.Waypoints[entry.CheckpointIndex].position;
                    if ((entry.Car.transform.position - target).sqrMagnitude > radiusSquared)
                    {
                        break;
                    }

                    entry.CheckpointIndex++;
                    if (entry.CheckpointIndex >= checkpointCount)
                    {
                        entry.CheckpointIndex = 0;
                        entry.Lap++;
                        float lapTime = SessionClock - entry.LapStartTime;
                        entry.LastLap = lapTime;
                        entry.LapStartTime = SessionClock;

                        if (lapTime < entry.BestLap)
                        {
                            entry.BestLap = lapTime;
                        }

                        if (entry.Car == player && lapTime < BestLapSeconds)
                        {
                            BestLapSeconds = lapTime;
                        }

                        CarFinished?.Invoke(entry.Car);

                        if (session == SessionType.Race && entry.Lap > totalLaps)
                        {
                            IsFinished = true;
                        }
                    }
                }

                entry.Distance = (entry.Lap - 1) * track.LapLengthMeters + entry.CheckpointIndex * track.WaypointSpacing;
                if (entry.Car == player)
                {
                    CurrentLap = Mathf.Min(entry.Lap, totalLaps);
                }
            }

            UpdateStandings();
        }

        private void UpdateStandings()
        {
            entries.Sort((a, b) => b.Distance.CompareTo(a.Distance));

            for (int i = 0; i < entries.Count; i++)
            {
                if (entries[i].Car == player)
                {
                    PlayerPosition = i + 1;
                    break;
                }
            }
        }
    }
}
