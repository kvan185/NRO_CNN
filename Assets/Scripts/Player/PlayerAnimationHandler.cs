using UnityEngine;
using NRO_CNN.Core;

namespace NRO_CNN.Player
{
    public class PlayerAnimationHandler : MonoBehaviour
    {
        private Animator anim;
        private Rigidbody2D rb;
        private CharacterMovement movement;

        private void Awake()
        {
            anim = GetComponent<Animator>();
            rb = GetComponent<Rigidbody2D>();
            movement = GetComponent<CharacterMovement>();
        }

        private void Update()
        {
            UpdateAnimation();
            HandleFlip();
        }

        private void UpdateAnimation()
        {
            if (anim == null) return;

            // Kiểm tra tốc độ di chuyển ngang
            bool isWalking = Mathf.Abs(rb.linearVelocity.x) > 0.1f;
            anim.SetBool("isWalking", isWalking);

            // Kiểm tra trạng thái trên không (Nếu bạn có dùng Jump)
            // anim.SetBool("isGrounded", movement.IsGrounded());
        }

        private void HandleFlip()
        {
            // Quay mặt dựa trên vận tốc thực tế của Rigidbody
            if (rb.linearVelocity.x > 0.1f)
            {
                transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
            }
            else if (rb.linearVelocity.x < -0.1f)
            {
                transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
            }
        }
        
        // Hàm này có thể gọi từ các script Skill để chạy animation tấn công
        public void PlayAttack()
        {
            if (anim != null) anim.SetTrigger("attack");
        }
    }
}
