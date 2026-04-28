using UnityEngine;
using NRO_CNN.Core;
using NRO_CNN.GuSystem;

namespace NRO_CNN.AI
{
    [RequireComponent(typeof(CharacterStats), typeof(CharacterMovement))]
    public class GuUserEnemy : MonoBehaviour
    {
        [Header("AI Settings")]
        public float detectionRange = 12f;
        public LayerMask playerLayer;

        [Header("Gu Combat")]
        public GuBase equippedGu;
        
        private CharacterStats stats;
        private CharacterMovement movement;
        private Transform player;
        private float lastAttackTime;

        private void Awake()
        {
            stats = GetComponent<CharacterStats>();
            movement = GetComponent<CharacterMovement>();
        }

        private void Update()
        {
            DetectPlayer();

            if (player != null)
            {
                ChaseAndAttack();
            }
            else
            {
                movement.Move(0);
            }
        }

        void DetectPlayer()
        {
            Collider2D hit = Physics2D.OverlapCircle(transform.position, detectionRange, playerLayer);
            if (hit != null)
                player = hit.transform;
            else
                player = null;
        }

        void ChaseAndAttack()
        {
            float distance = Vector2.Distance(transform.position, player.position);
            float dir = Mathf.Sign(player.position.x - transform.position.x);

            float attackRange = (equippedGu != null) ? equippedGu.attackRange : 2f;

            if (distance > attackRange)
            {
                movement.Move(dir);
            }
            else
            {
                movement.Move(0);
                if (equippedGu != null && Time.time >= lastAttackTime + equippedGu.cooldown)
                {
                    equippedGu.Activate(this.gameObject);
                    lastAttackTime = Time.time;
                    Debug.Log($"[GuUser] Attacking with {equippedGu.guName}");
                }
            }
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, detectionRange);
            if (equippedGu != null)
            {
                Gizmos.color = Color.yellow;
                Gizmos.DrawWireSphere(transform.position, equippedGu.attackRange);
            }
        }
    }
}
