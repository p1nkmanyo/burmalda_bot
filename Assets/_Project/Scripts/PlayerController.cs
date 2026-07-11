using UnityEngine;

namespace PitchRush
{
    [RequireComponent(typeof(Rigidbody))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Movement Settings")]
        public float forwardSpeed = 10f;
        public float sideSpeed = 15f;

        [Header("Jump Settings")]
        public float jumpForce = 7f;
        public LayerMask groundLayer;
        public Transform groundCheck;
        public float groundCheckRadius = 0.2f;

        [Header("Mobile Input")]
        public float swipeThreshold = 50f;

        private Rigidbody rb;
        private bool isGrounded;
        private Vector2 touchStartPos;
        private Vector2 touchEndPos;

        // Boundaries for moving left and right
        public float minX = -3f;
        public float maxX = 3f;

        // Current horizontal movement requested by input
        private float currentSideMovement = 0f;
        private bool jumpRequested = false;

        void Start()
        {
            rb = GetComponent<Rigidbody>();
        }

        void Update()
        {
            CheckGrounded();
            HandleInput();
        }

        void FixedUpdate()
        {
            // Consolidate movement into FixedUpdate using global directions
            Vector3 targetPosition = rb.position;

            // 1. Move forward based on global Z
            targetPosition += Vector3.forward * forwardSpeed * Time.fixedDeltaTime;

            // 2. Move sideways based on global X and current input
            targetPosition += Vector3.right * currentSideMovement * Time.fixedDeltaTime;

            // Reset side movement (for frame-by-frame updates like keys/drag)
            currentSideMovement = 0f;

            // Apply bounds to X
            targetPosition.x = Mathf.Clamp(targetPosition.x, minX, maxX);

            rb.MovePosition(targetPosition);

            // Handle jumping in FixedUpdate
            if (jumpRequested)
            {
                rb.velocity = new Vector3(rb.velocity.x, 0f, rb.velocity.z); // Reset vertical velocity
                rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
                jumpRequested = false;
            }
        }

        private void HandleInput()
        {
            // PC / Editor Input
            if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
            {
                currentSideMovement = -sideSpeed;
            }
            else if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
            {
                currentSideMovement = sideSpeed;
            }

            if ((Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.UpArrow)) && isGrounded)
            {
                jumpRequested = true;
            }

            // Mobile Touch Input
            if (Input.touchCount > 0)
            {
                Touch touch = Input.GetTouch(0);

                if (touch.phase == TouchPhase.Began)
                {
                    touchStartPos = touch.position;
                    touchEndPos = touch.position;
                }
                else if (touch.phase == TouchPhase.Moved)
                {
                    touchEndPos = touch.position;

                    // Directly apply movement based on finger drag delta
                    float screenWidth = Screen.width;
                    float moveDelta = (touch.deltaPosition.x / screenWidth) * sideSpeed * 200f; // Scale multiplier for touch
                    currentSideMovement = moveDelta;
                }
                else if (touch.phase == TouchPhase.Ended)
                {
                    touchEndPos = touch.position;
                    DetectSwipe();
                }
            }
        }

        private void DetectSwipe()
        {
            if (Vector2.Distance(touchStartPos, touchEndPos) >= swipeThreshold)
            {
                // Swipe Up to Jump
                Vector2 direction = touchEndPos - touchStartPos;
                if (Mathf.Abs(direction.y) > Mathf.Abs(direction.x) && direction.y > 0)
                {
                    if (isGrounded)
                    {
                        jumpRequested = true;
                    }
                }
            }
        }

        private void CheckGrounded()
        {
            if (groundCheck != null)
            {
                isGrounded = Physics.CheckSphere(groundCheck.position, groundCheckRadius, groundLayer);
            }
            else
            {
                // Fallback: raycast from center of object
                isGrounded = Physics.Raycast(transform.position, Vector3.down, 1.1f, groundLayer);
            }
        }

        private void OnDrawGizmosSelected()
        {
            if (groundCheck != null)
            {
                Gizmos.color = Color.red;
                Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
            }
        }
    }
}
