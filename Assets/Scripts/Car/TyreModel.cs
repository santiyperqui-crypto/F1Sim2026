using UnityEngine;

namespace F1Sim.Car
{
    [System.Serializable]
    public sealed class TyreModel
    {
        public enum Compound
        {
            Soft,
            Medium,
            Hard,
            Intermediate,
            Wet
        }

        public Compound CurrentCompound = Compound.Medium;
        public float Wear;
        public float Temperature = 90f;

        public float CompoundGrip
        {
            get
            {
                switch (CurrentCompound)
                {
                    case Compound.Soft: return 1.04f;
                    case Compound.Medium: return 1f;
                    case Compound.Hard: return 0.96f;
                    case Compound.Intermediate: return 0.82f;
                    case Compound.Wet: return 0.72f;
                    default: return 1f;
                }
            }
        }

        public float TemperatureGrip
        {
            get
            {
                float optimum = CurrentCompound == Compound.Soft ? 92f : 88f;
                float delta = Mathf.Abs(Temperature - optimum);
                return Mathf.Lerp(0.72f, 1f, Mathf.Clamp01(1f - delta / 70f));
            }
        }

        public float GripMultiplier => Mathf.Lerp(1f, 0.72f, Mathf.Clamp01(Wear)) * CompoundGrip * TemperatureGrip;

        public void Change(Compound compound)
        {
            CurrentCompound = compound;
            Wear = 0f;
            Temperature = compound == Compound.Soft ? 85f : compound == Compound.Hard ? 95f : 90f;
        }

        public void Simulate(float slip, float speedKph, float ambientTemperature, float deltaTime)
        {
            float target = ambientTemperature + Mathf.Clamp(speedKph * 0.55f + slip * 12f, 0f, 95f);
            Temperature = Mathf.Lerp(Temperature, target, 1f - Mathf.Exp(-0.32f * deltaTime));
            Wear = Mathf.Clamp01(Wear + slip * deltaTime * 0.0009f);
        }
    }
}
