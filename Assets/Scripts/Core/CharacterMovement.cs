using UnityEngine;

namespace NRO_CNN.Core
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class CharacterMovement : MonoBehaviour
    {
        [Header("Movement Settings")]
        public float moveSpeed = 8f;
        public float jumpForce = 12f;
        
        [Header("Ground Detection")]
        public Transform groundCheck;
        public float groundCheckRadius = 0.2f;
        public LayerMask groundLayer;

        private Rigidbody2D rb;
        private Animator anim;
        private bool isGrounded;
        private Vector3 originalScale;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            anim = GetComponent<Animator>();
            originalScale = transform.localScale;
        }

        private float moveDirection;

        private void FixedUpdate()
        {
            CheckGround();
            ApplyMovement();
        }

        private void ApplyMovement()
        {
            rb.linearVelocity = new Vector2(moveDirection * moveSpeed, rb.linearVelocity.y);

            if (moveDirection != 0)
            {
                transform.localScale = new Vector3(Mathf.Sign(moveDirection) * originalScale.x, originalScale.y, originalScale.z);
            }

            if (anim != null)
            {
                anim.SetBool("isWalking", Mathf.Abs(moveDirection) > 0.1f);
            }
        }

        public void Move(float direction)
        {
            moveDirection = direction;
        }



        public void Jump()
        {
            if (isGrounded)
            {
                rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
                isGrounded = false;
            }
        }

        private void CheckGround()
        {
            if (groundCheck != null)
            {
                isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
            }
            else
            {
                // Fallback nếu không có GroundCheck object
                isGrounded = rb.linearVelocity.y == 0;
            }

            if (anim != null)
            {
                // anim.SetBool("isGrounded", isGrounded);
            }
        }

        public bool IsGrounded() => isGrounded;
    }
}
