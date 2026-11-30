using F1Sim.Car;
using UnityEngine;

namespace F1Sim.Cameras
{
    [RequireComponent(typeof(Camera))]
    public sealed class ChaseCamera : MonoBehaviour
    {
        [SerializeField] private CarController target;
        [SerializeField] private Vector3 offset = new Vector3(0f, 2.2f, -6.5f);
        [SerializeField] private float positionSmooth = 8f;
        [SerializeField] private float rotationSmooth = 10f;
        [SerializeField] private float fovBase = 62f;
        [SerializeField] private float fovSpeedGain = 18f;

        private Camera cameraComponent;

        private void Awake()
        {
            cameraComponent = GetComponent<Camera>();
        }

        private void LateUpdate()
        {
            if (target == null)
            {
                return;
            }

            Vector3 desired = target.transform.TransformPoint(offset);
            float positionFactor = 1f - Mathf.Exp(-positionSmooth * Time.deltaTime);
            transform.position = Vector3.Lerp(transform.position, desired, positionFactor);

            Vector3 lookPoint = target.transform.position + target.transform.forward * 8f;
            Quaternion desiredRotation = Quaternion.LookRotation(lookPoint - transform.position, Vector3.up);
            float rotationFactor = 1f - Mathf.Exp(-rotationSmooth * Time.deltaTime);
            transform.rotation = Quaternion.Slerp(transform.rotation, desiredRotation, rotationFactor);

            float targetFov = fovBase + fovSpeedGain * Mathf.Clamp01(target.SpeedKph / 360f);
            cameraComponent.fieldOfView = Mathf.Lerp(cameraComponent.fieldOfView, targetFov, Time.deltaTime * 3f);
        }
    }
}
