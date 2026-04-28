using UnityEngine;
using NRO_CNN.Core;

namespace NRO_CNN.Combat
{
    public class CombatManager : MonoBehaviour
    {
        public static CombatManager Instance { get; private set; }

        [Header("Effects")]
        public GameObject damagePopupPrefab;

        private void Awake()
        {
            if (Instance == null) Instance = this;
            else Destroy(gameObject);
        }

        public void ApplyDamage(GameObject attacker, GameObject victim, float amount)
        {
            Debug.Log($"[CombatManager] CALLED: {attacker.name} -> {victim.name} ({amount} dmg)");
            CharacterStats victimStats = victim.GetComponent<CharacterStats>();
            
            if (victimStats != null)
            {
                Debug.Log($"[CombatManager] Victim Stats found. Health before: {victimStats.currentHealth}");
                victimStats.TakeDamage(amount);
                Debug.Log($"[CombatManager] Health after: {victimStats.currentHealth}");
                
                UpdateTargetHUD(attacker, victim);

                // Spawn damage popup
                if (damagePopupPrefab != null)
                {
                    SpawnDamagePopup(victim.transform.position, amount);
                }
            }
            else
            {
                Debug.LogError($"[CombatManager] CRITICAL: {victim.name} DOES NOT HAVE CharacterStats component!");
            }
        }

        private void UpdateTargetHUD(GameObject attacker, GameObject victim)
        {
            if (NRO_CNN.UI.TargetHUD.Instance == null)
            {
                Debug.LogWarning("[CombatManager] TargetHUD Instance is MISSING from scene!");
                return;
            }

            // Nếu người chơi là kẻ tấn công, hiện máu kẻ địch
            if (attacker.CompareTag("Player"))
            {
                Debug.Log($"[CombatManager] Updating HUD for Player Attack on {victim.name}");
                NRO_CNN.UI.TargetHUD.Instance.SetTarget(victim);
            }
            // Nếu người chơi là nạn nhân, hiện máu kẻ đang đánh mình
            else if (victim.CompareTag("Player"))
            {
                Debug.Log($"[CombatManager] Updating HUD for Enemy Attack from {attacker.name}");
                NRO_CNN.UI.TargetHUD.Instance.SetTarget(attacker);
            }
        }


        private void SpawnDamagePopup(Vector3 position, float damage)
        {
            GameObject popup = Instantiate(damagePopupPrefab, position + Vector3.up, Quaternion.identity);
            var popupScript = popup.GetComponent<NRO_CNN.UI.DamagePopup>();
            if (popupScript != null)
            {
                popupScript.Setup(damage);
            }
        }
    }
}

