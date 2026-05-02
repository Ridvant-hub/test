using UnityEngine;

namespace Core
{
    /// <summary>
    /// Third-person style follow: position tracks the target with a fixed world-space offset.
    /// Camera rotation never turns with the train — only translation is applied (optional fixed viewing angles).
    /// </summary>
    public class TrainCameraFollow : MonoBehaviour
    {
        [Header("Target")]
        [SerializeField] private Transform target;

        [Header("Follow")]
        [Tooltip("Offset from target position in world axes (e.g. above and behind).")]
        [SerializeField] private Vector3 worldOffset = new Vector3(0f, 8f, -10f);

        [SerializeField] private float followLerpSpeed = 6f;

        [Header("Rotation")]
        [Tooltip("If true, rotation is forced every frame — panning only, no orbit or follow-yaw.")]
        [SerializeField] private bool lockRotation = true;

        [Tooltip("Fixed camera orientation in world space while following (e.g. tilt down, yaw 0).")]
        [SerializeField] private Vector3 fixedEulerAngles = new Vector3(35f, 0f, 0f);

        private Quaternion _fixedRotation;

        private void Awake()
        {
            _fixedRotation = Quaternion.Euler(fixedEulerAngles);
        }

        private void LateUpdate()
        {
            if (target == null)
            {
                return;
            }

            Vector3 desired = target.position + worldOffset;
            transform.position = Vector3.Lerp(transform.position, desired, Time.deltaTime * followLerpSpeed);

            if (lockRotation)
            {
                _fixedRotation = Quaternion.Euler(fixedEulerAngles);
                transform.rotation = _fixedRotation;
            }
        }

        private void OnValidate()
        {
            _fixedRotation = Quaternion.Euler(fixedEulerAngles);
        }
    }
}
