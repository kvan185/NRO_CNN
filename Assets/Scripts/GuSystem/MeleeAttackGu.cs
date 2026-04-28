using UnityEngine;
using NRO_CNN.Core;
using NRO_CNN.Combat;

namespace NRO_CNN.GuSystem
{
    [CreateAssetMenu(fileName = "NewMeleeGu", menuName = "Gu System/Melee Attack Gu")]
    public class MeleeAttackGu : GuBase
    {
        public LayerMask targetLayer;

        public override void Activate(GameObject user)
        {
            float dir = user.transform.localScale.x > 0 ? 1 : -1;
            Vector2 attackPoint = (Vector2)user.transform.position + new Vector2(dir * (attackRange / 2f), 0);

            // Detect targets
            Collider2D[] hitTargets = Physics2D.OverlapCircleAll(attackPoint, attackRange / 2f, targetLayer);
            
            foreach (Collider2D target in hitTargets)
            {
                if (target.gameObject == user) continue;

                if (CombatManager.Instance != null)
                {
                    CombatManager.Instance.ApplyDamage(user, target.gameObject, damage);
                }
                else
                {
                    CharacterStats targetStats = target.GetComponent<CharacterStats>();
                    if (targetStats != null) targetStats.TakeDamage(damage);
                }
            }
        }
    }
}

