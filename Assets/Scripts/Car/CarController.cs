using UnityEngine;

namespace F1Sim.Car
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class CarController : MonoBehaviour
    {
        [SerializeField] private CarSetup setup;
        [SerializeField] private string driverName = "Piloto";
        [SerializeField] private int carNumber = 1;
        [SerializeField] private Transform[] wheelVisuals;

        private Rigidbody rb;
        private CarInputFrame frame;
        private TyreModel tyres = new TyreModel();
        private EnergySystem ers = new EnergySystem();
        private float currentSteer;
        private float speedKph;

        public CarSetup Setup => setup;
        public TyreModel Tyres => tyres;
        public EnergySystem Ers => ers;
        public float SpeedKph => speedKph;
        public bool DrsActive { get; private set; }
        public string DriverName => driverName;
        public int CarNumber => carNumber;

        private Vector3 LinearVelocity
        {
#if UNITY_6000_0_OR_NEWER
            get => rb.linearVelocity;
            set => rb.linearVelocity = value;
#else
            get => rb.velocity;
            set => rb.velocity = value;
#endif
        }

        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
            if (setup == null)
            {
                setup = ScriptableObject.CreateInstance<CarSetup>();
            }

            rb.mass = setup.Mass;
            rb.drag = 0f;
            rb.angularDrag = 0.6f;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            rb.centerOfMass = new Vector3(0f, -0.25f, 0.1f);
            rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
            ers.Initialise(setup);
        }

        public void SetInput(CarInputFrame input)
        {
            frame = input;
        }

        public void ResetToTrack(Vector3 position, Quaternion rotation)
        {
            LinearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            transform.SetPositionAndRotation(position, rotation);
            currentSteer = 0f;
            speedKph = 0f;
        }

        private void FixedUpdate()
        {
            float deltaTime = Time.fixedDeltaTime;
            Vector3 velocity = LinearVelocity;
            Vector3 localVelocity = transform.InverseTransformDirection(velocity);
            float forwardSpeed = localVelocity.z;
            speedKph = velocity.magnitude * 3.6f;

            float throttle = Mathf.Clamp01(frame.Throttle);
            float brake = Mathf.Clamp01(frame.Brake);
            currentSteer = Mathf.MoveTowards(currentSteer, Mathf.Clamp(frame.Steer, -1f, 1f), 4f * deltaTime);

            float speedRatio = Mathf.Clamp01(speedKph / setup.MaxSpeedKph);
            float engineForce = setup.EngineForce * setup.PowerCurve.Evaluate(speedRatio) * throttle;

            float ersEnergyKj = frame.DeployErs ? ers.Deploy(deltaTime) : 0f;
            float maxDeployKj = Mathf.Max(0.0001f, setup.ErsDeployKw * deltaTime);
            float ersForce = setup.ErsBoostForce * (ersEnergyKj / maxDeployKj);

            DrsActive = frame.Drs && speedKph > 180f && Mathf.Abs(currentSteer) < 0.55f;
            float dragArea = setup.FrontalArea * setup.DragCoefficient * (DrsActive ? 1f - setup.DrsDragReduction : 1f);
            float drag = 0.5f * 1.225f * dragArea * velocity.sqrMagnitude;
            float downforce = setup.DownforceCoefficient * velocity.sqrMagnitude;

            Vector3 forward = transform.forward;
            Vector3 right = transform.right;
            float brakeForce = setup.BrakeForce * brake * Mathf.Sign(forwardSpeed);
            float longitudinalForce = engineForce + ersForce - brakeForce;

            Vector3 force = forward * longitudinalForce + Vector3.down * downforce;
            if (velocity.sqrMagnitude > 0.01f)
            {
                force -= velocity.normalized * drag;
                force -= velocity.normalized * (0.02f * velocity.sqrMagnitude);
            }

            rb.AddForce(force, ForceMode.Force);

            float grip = setup.TyreFriction * tyres.GripMultiplier * (setup.Mass * Mathf.Abs(Physics.gravity.y) + downforce);
            float lateralAvailable = Mathf.Sqrt(Mathf.Max(0f, grip * grip - longitudinalForce * longitudinalForce));
            float lateralSpeed = Vector3.Dot(velocity, right);
            float lateralForce = Mathf.Clamp(-lateralSpeed * setup.Mass / deltaTime, -lateralAvailable, lateralAvailable);
            rb.AddForce(right * lateralForce, ForceMode.Force);

            float steerAngle = currentSteer * setup.MaxSteerAngle * Mathf.Deg2Rad;
            float targetYawRate = Mathf.Clamp(forwardSpeed * Mathf.Tan(steerAngle) / setup.WheelBase, -3.5f, 3.5f);
            float yawTorque = (targetYawRate - rb.angularVelocity.y) * setup.Mass * 1.8f;
            rb.AddTorque(Vector3.up * yawTorque, ForceMode.Force);

            float slip = Mathf.Abs(lateralSpeed) + Mathf.Abs(forwardSpeed) * Mathf.Abs(currentSteer) * 0.2f;
            tyres.Simulate(slip, speedKph, 25f, deltaTime);

            if (brake > 0f)
            {
                ers.Harvest(brakeForce * Mathf.Abs(forwardSpeed) * deltaTime / 1000f * 0.5f);
            }

            if (wheelVisuals != null)
            {
                foreach (Transform wheel in wheelVisuals)
                {
                    if (wheel != null)
                    {
                        wheel.Rotate(Vector3.right, forwardSpeed / 0.36f * Mathf.Rad2Deg * deltaTime);
                    }
                }
            }
        }
    }
}
