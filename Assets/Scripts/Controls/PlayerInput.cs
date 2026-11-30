using F1Sim.Car;
using UnityEngine;

namespace F1Sim.Controls
{
    [RequireComponent(typeof(CarController))]
    public sealed class PlayerInput : MonoBehaviour
    {
        [SerializeField] private CarController target;
        [SerializeField] private float touchSteerSensitivity = 0.006f;

        private bool drsRequested;
        private int steerTouchId = -1;
        private Vector2 steerTouchStart;
        private float touchSteer;

        private void Awake()
        {
            if (target == null)
            {
                target = GetComponent<CarController>();
            }
        }

        private void Update()
        {
            float throttle = 0f;
            float brake = 0f;
            float steer = 0f;
            bool ers = false;
            bool drs = false;

            if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
            {
                throttle = 1f;
            }

            if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
            {
                brake = 1f;
            }

            if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
            {
                steer -= 1f;
            }

            if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
            {
                steer += 1f;
            }

            if (Input.GetKeyDown(KeyCode.Space))
            {
                drsRequested = !drsRequested;
            }

            if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift))
            {
                ers = true;
            }

            drs = drsRequested;

            for (int i = 0; i < Input.touchCount; i++)
            {
                Touch touch = Input.GetTouch(i);

                if (touch.phase == TouchPhase.Began && touch.position.x < Screen.width * 0.45f)
                {
                    steerTouchId = touch.fingerId;
                    steerTouchStart = touch.position;
                }

                if (touch.fingerId == steerTouchId)
                {
                    if (touch.phase == TouchPhase.Moved || touch.phase == TouchPhase.Stationary)
                    {
                        touchSteer = Mathf.Clamp((touch.position.x - steerTouchStart.x) * touchSteerSensitivity, -1f, 1f);
                    }

                    if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
                    {
                        steerTouchId = -1;
                        touchSteer = 0f;
                    }
                }

                if (touch.position.x >= Screen.width * 0.55f)
                {
                    if (touch.position.y < Screen.height * 0.4f)
                    {
                        throttle = 1f;
                    }
                    else if (touch.position.y < Screen.height * 0.75f)
                    {
                        brake = 1f;
                    }

                    if (touch.position.x > Screen.width * 0.85f && touch.position.y > Screen.height * 0.75f)
                    {
                        ers = true;
                    }

                    if (touch.position.x > Screen.width * 0.85f && touch.position.y < Screen.height * 0.12f)
                    {
                        drs = true;
                    }
                }
            }

            steer = Mathf.Abs(steer) > 0.01f ? steer : touchSteer;

            target.SetInput(new CarInputFrame
            {
                Throttle = throttle,
                Brake = brake,
                Steer = steer,
                Drs = drs,
                DeployErs = ers
            });
        }
    }
}
