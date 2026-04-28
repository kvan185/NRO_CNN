using UnityEngine;
using UnityEngine.Events;
using System.Collections;

namespace NRO_CNN.Core
{
    public enum CultivationRank
    {
        Rank1_GreenCopper,
        Rank2_RedSteel,
        Rank3_WhiteSilver,
        Rank4_YellowGold,
        Rank5_PurpleCrystal
    }

    public class CharacterStats : MonoBehaviour
    {
        [Header("Health Settings")]
        public float maxHealth = 100f;
        public float currentHealth;
        
        [Header("Essence Settings (Optional)")]
        public bool hasEssence = false;
        public CultivationRank currentRank = CultivationRank.Rank1_GreenCopper;
        public float maxEssence = 100f;
        public float currentEssence = 100f;
        public float essenceRecoveryRate = 5f;
        public Color essenceColor = Color.green;

        [Header("Respawn Settings")]
        public bool canRespawn = true;
        public float respawnDelay = 5f;
        public Vector3 spawnPosition;
        public bool useInitialPositionAsSpawn = true;

        [Header("Events")]
        public UnityEvent onDeath;
        public UnityEvent onTakeDamage;
        public UnityEvent<float> onHealthChanged;
        public UnityEvent<float> onEssenceChanged;

        private bool isDead = false;
        private CultivationRank lastRank;
        private MonoBehaviour[] otherScripts;
        private SpriteRenderer[] renderers;
        private Collider2D[] colliders;
        private Rigidbody2D rb;

        private void Awake()
        {
            currentHealth = maxHealth;
            currentEssence = maxEssence;
            lastRank = currentRank;
            
            renderers = GetComponentsInChildren<SpriteRenderer>();
            colliders = GetComponentsInChildren<Collider2D>();
            rb = GetComponent<Rigidbody2D>();
            
            if (useInitialPositionAsSpawn)
                spawnPosition = transform.position;

            UpdateRankStats();
        }

        private void Update()
        {
            if (isDead) return;

            if (hasEssence)
            {
                if (currentRank != lastRank)
                {
                    lastRank = currentRank;
                    UpdateRankStats();
                }
                RecoverEssence();
            }
        }

        #region Health Logic
        public void TakeDamage(float amount)
        {
            if (isDead) return;

            currentHealth -= amount;
            currentHealth = Mathf.Max(currentHealth, 0);
            
            onTakeDamage?.Invoke();
            onHealthChanged?.Invoke(currentHealth);

            if (currentHealth <= 0)
            {
                Die();
            }
        }

        public void FullHeal()
        {
            currentHealth = maxHealth;
            onHealthChanged?.Invoke(currentHealth);
            isDead = false;
        }

        private void Die()
        {
            isDead = true;
            onDeath?.Invoke();
            Debug.Log($"[CharacterStats] {gameObject.name} died.");

            if (canRespawn)
            {
                StartCoroutine(RespawnCoroutine());
            }
        }
        #endregion

        #region Essence Logic
        void RecoverEssence()
        {
            if (currentEssence < maxEssence)
            {
                currentEssence += essenceRecoveryRate * Time.deltaTime;
                currentEssence = Mathf.Min(currentEssence, maxEssence);
                onEssenceChanged?.Invoke(currentEssence);
            }
        }

        public bool ConsumeEssence(float amount)
        {
            if (!hasEssence) return true; // Non-essence users can "use" anything for free? Or block? Let's say free.
            
            if (currentEssence >= amount)
            {
                currentEssence -= amount;
                onEssenceChanged?.Invoke(currentEssence);
                return true;
            }
            return false;
        }

        public void UpdateRankStats()
        {
            if (!hasEssence) return;

            switch (currentRank)
            {
                case CultivationRank.Rank1_GreenCopper:
                    essenceColor = new Color(0.1f, 0.8f, 0.2f);
                    maxEssence = 100f;
                    break;
                case CultivationRank.Rank2_RedSteel:
                    essenceColor = new Color(0.8f, 0.1f, 0.1f);
                    maxEssence = 250f;
                    break;
                case CultivationRank.Rank3_WhiteSilver:
                    essenceColor = new Color(0.9f, 0.9f, 1f);
                    maxEssence = 600f;
                    break;
                case CultivationRank.Rank4_YellowGold:
                    essenceColor = new Color(1f, 0.8f, 0.1f);
                    maxEssence = 1500f;
                    break;
                case CultivationRank.Rank5_PurpleCrystal:
                    essenceColor = new Color(0.6f, 0.1f, 0.8f);
                    maxEssence = 4000f;
                    break;
            }
            onEssenceChanged?.Invoke(currentEssence);
        }
        #endregion

        #region Respawn Logic
        private IEnumerator RespawnCoroutine()
        {
            SetState(false);
            yield return new WaitForSeconds(respawnDelay);

            transform.position = spawnPosition;
            if (rb != null) rb.linearVelocity = Vector2.zero;
            
            FullHeal();
            if (hasEssence) currentEssence = maxEssence;
            
            SetState(true);
            Debug.Log($"[CharacterStats] {gameObject.name} respawned.");
        }

        private void SetState(bool active)
        {
            // Tắt/Mở các script điều khiển (PlayerController, AI)
            MonoBehaviour[] scripts = GetComponents<MonoBehaviour>();
            foreach (var script in scripts)
            {
                if (script != this) script.enabled = active;
            }

            foreach (var r in renderers) r.enabled = active;
            foreach (var c in colliders) c.enabled = active;
            if (rb != null) rb.simulated = active;
        }
        #endregion
    }
}
