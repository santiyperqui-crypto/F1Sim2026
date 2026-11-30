using UnityEngine;

namespace F1Sim.Car
{
    [CreateAssetMenu(menuName = "F1Sim/Car Setup")]
    public sealed class CarSetup : ScriptableObject
    {
        public float Mass = 798f;
        public float EngineForce = 16000f;
        public float BrakeForce = 24000f;
        public float MaxSteerAngle = 24f;
        public float WheelBase = 3.6f;
        public float DragCoefficient = 0.9f;
        public float FrontalArea = 1.5f;
        public float DownforceCoefficient = 3.2f;
        public float TyreFriction = 1.65f;
        public float DrsDragReduction = 0.28f;
        public float ErsBoostForce = 4500f;
        public float ErsCapacityKj = 4000f;
        public float ErsDeployKw = 120f;
        public float MaxSpeedKph = 360f;
        public AnimationCurve PowerCurve = AnimationCurve.Linear(0f, 1f, 1f, 1f);
    }
}
