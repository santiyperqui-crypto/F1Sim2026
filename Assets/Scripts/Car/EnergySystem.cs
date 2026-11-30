using UnityEngine;

namespace F1Sim.Car
{
    [System.Serializable]
    public sealed class EnergySystem
    {
        public float ChargeKj;
        private CarSetup setup;

        public float Charge01 => setup == null || setup.ErsCapacityKj <= 0f ? 0f : Mathf.Clamp01(ChargeKj / setup.ErsCapacityKj);

        public void Initialise(CarSetup carSetup)
        {
            setup = carSetup;
            ChargeKj = setup == null ? 0f : setup.ErsCapacityKj;
        }

        public float Deploy(float deltaTime)
        {
            if (setup == null || ChargeKj <= 0f)
            {
                return 0f;
            }

            float requested = setup.ErsDeployKw * deltaTime;
            float delivered = Mathf.Min(ChargeKj, requested);
            ChargeKj -= delivered;
            return delivered;
        }

        public void Harvest(float energyKj)
        {
            if (setup == null || energyKj <= 0f)
            {
                return;
            }

            ChargeKj = Mathf.Min(setup.ErsCapacityKj, ChargeKj + energyKj);
        }
    }
}
