using UnityEngine;
using NRO_CNN.Combat;

namespace NRO_CNN.Projectiles
{
    public class ProjectileLogic : MonoBehaviour
    {
        [Header("Settings")]
        public float damage = 20f;
        public string targetTag = "Enemy";
        public GameObject owner;

        [Header("Effects")]
        public GameObject hitEffectPrefab;

        private float spawnTime;
        private float safeTime = 0.1f; // Không nổ trong 0.1s đầu để tránh kẹt người bắn

        public void Setup(GameObject shooter, string target, float dmg)
        {
            owner = shooter;
            targetTag = target;
            damage = dmg;
            spawnTime = Time.time;
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            // 1. Bỏ qua va chạm với chính người bắn và đồng đội
            if (owner != null)
            {
                if (collision.gameObject == owner) return;
                if (collision.CompareTag(owner.tag)) return;
            }

            // 2. Kiểm tra va chạm với mục tiêu
            if (collision.CompareTag(targetTag))
            {
                HandleHit(collision.gameObject);
                return;
            }

            // 3. Va chạm với mặt đất (Bỏ qua trong 0.1s đầu để tránh nổ ngay dưới chân)
            if (Time.time > spawnTime + safeTime)
            {
                if (collision.CompareTag("Ground") || collision.gameObject.layer == LayerMask.NameToLayer("Ground"))
                {
                    Debug.Log($"[Projectile] Hit Ground: {collision.name}");
                    DestroyProjectile();
                }
            }
        }

        private void HandleHit(GameObject victim)
        {
            Debug.Log($"[Projectile] HIT: {victim.name} for {damage} damage!");
            
            if (CombatManager.Instance != null)
            {
                CombatManager.Instance.ApplyDamage(owner != null ? owner : gameObject, victim, damage);
            }

            DestroyProjectile();
        }

        private void DestroyProjectile()
        {
            if (hitEffectPrefab != null)
            {
                Instantiate(hitEffectPrefab, transform.position, Quaternion.identity);
            }
            Destroy(gameObject);
        }
    }
}
