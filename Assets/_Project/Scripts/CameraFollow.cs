using UnityEngine;

namespace PitchRush
{
    public class CameraFollow : MonoBehaviour
    {
        [Header("Target Settings")]
        public Transform target;
        public Vector3 offset = new Vector3(0f, 5f, -10f);

        [Header("Follow Settings")]
        [Range(1f, 10f)]
        public float smoothSpeed = 5f;

        // Options for axes to follow
        public bool followX = true;
        public bool followY = true;
        public bool followZ = true;

        private void LateUpdate()
        {
            if (target == null)
            {
                return;
            }

            // Desired position based on offset
            Vector3 desiredPosition = target.position + offset;

            // Current position
            Vector3 currentPosition = transform.position;

            // Only follow on specified axes
            float targetX = followX ? desiredPosition.x : currentPosition.x;
            float targetY = followY ? desiredPosition.y : currentPosition.y;
            float targetZ = followZ ? desiredPosition.z : currentPosition.z;

            Vector3 finalDesiredPosition = new Vector3(targetX, targetY, targetZ);

            // Smooth transition
            Vector3 smoothedPosition = Vector3.Lerp(transform.position, finalDesiredPosition, smoothSpeed * Time.deltaTime);

            transform.position = smoothedPosition;
        }
    }
}
