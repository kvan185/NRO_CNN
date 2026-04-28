using UnityEngine;
using NRO_CNN.Core;
using NRO_CNN.GuSystem;
using NRO_CNN.Combat;

namespace NRO_CNN.AI
{
    [RequireComponent(typeof(CharacterStats), typeof(CharacterMovement))]
    public class WildBear : MonoBehaviour
    {
        [Header("Detection Settings")]
        public float detectionRange = 7f;
        public LayerMask playerLayer;

        [Header("Patrol Settings")]
        public float patrolDistance = 5f;
        public float patrolSpeedMultiplier = 0.5f;

        [Header("Combat & Gu Settings")]
        public GuBase equippedGu;
        public float attackRange = 2.0f;
        public float damage = 10f;
        public float attackCooldown = 1.5f;

        private CharacterStats stats;
        private CharacterMovement movement;
        private Vector2 startPosition;
        private Transform target;
        private int patrolDirection = 1;
        private float nextAttackTime;

        private void Awake()
        {
            stats = GetComponent<CharacterStats>();
            movement = GetComponent<CharacterMovement>();
            startPosition = transform.position;
        }

        private void Update()
        {
            DetectPlayer();

            if (target != null)
            {
                ChasePlayer();
            }
            else
            {
                Patrol();
            }
        }

        void DetectPlayer()
        {
            Collider2D hit = Physics2D.OverlapCircle(transform.position, detectionRange, playerLayer);
            if (hit != null)
            {
                target = hit.transform;
            }
            else
            {
                target = null;
            }
        }

        void ChasePlayer()
        {
            float distance = Vector2.Distance(transform.position, target.position);
            float dir = Mathf.Sign(target.position.x - transform.position.x);

            if (distance > attackRange)
            {
                if (Time.frameCount % 60 == 0) Debug.Log($"[WildBear] Chasing... Distance: {distance:F2} > Range: {attackRange}");
                movement.Move(dir);
            }
            else
            {
                movement.Move(0);
                if (Time.time >= nextAttackTime)
                {
                    Debug.Log($"[WildBear] IN RANGE! Distance: {distance:F2} <= {attackRange}. Attacking now!");
                    Attack();
                }
                else
                {
                    if (Time.frameCount % 60 == 0) Debug.Log($"[WildBear] In range, waiting for cooldown: {nextAttackTime - Time.time:F1}s");
                }
            }
        }


        void Attack()
        {
            if (equippedGu != null)
            {
                if (stats.ConsumeEssence(equippedGu.essenceCost))
                {
                    Debug.Log($"[WildBear] ACTIVATE GU: {equippedGu.guName}");
                    equippedGu.Activate(this.gameObject);
                    nextAttackTime = Time.time + equippedGu.cooldown;
                }
            }
            else
            {
                if (CombatManager.Instance != null)
                {
                    Debug.Log($"[WildBear] SENDING DAMAGE: {damage} to {target.name}");
                    CombatManager.Instance.ApplyDamage(this.gameObject, target.gameObject, damage);
                    nextAttackTime = Time.time + attackCooldown;
                }
                else
                {
                    Debug.LogError("[WildBear] ERROR: CombatManager.Instance is NULL! Please check if [CombatManager] object is in Hierarchy.");
                    var playerStats = target.GetComponent<CharacterStats>();
                    if (playerStats != null) playerStats.TakeDamage(damage);
                    nextAttackTime = Time.time + attackCooldown;
                }
            }
        }


        void Patrol()
        {
            float currentX = transform.position.x;

            if (patrolDirection > 0 && currentX >= startPosition.x + patrolDistance)
            {
                patrolDirection = -1;
            }
            else if (patrolDirection < 0 && currentX <= startPosition.x - patrolDistance)
            {
                patrolDirection = 1;
            }

            movement.Move(patrolDirection * patrolSpeedMultiplier);
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, detectionRange);
            Gizmos.color = Color.green;
            Gizmos.DrawLine(new Vector2(startPosition.x - patrolDistance, transform.position.y), new Vector2(startPosition.x + patrolDistance, transform.position.y));
        }
    }
}
