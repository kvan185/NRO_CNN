using UnityEngine;
using UnityEngine.UI;
using NRO_CNN.Core;

namespace NRO_CNN.UI
{
    public class GeneralHealthUI : MonoBehaviour
    {
        [Header("References")]
        public CharacterStats stats;
        public Image healthFillImage;
        public UIPolish uiPolish;
        public bool isPlayer = false; // Nếu là Player thì sẽ rung cả màn hình
        
        [Header("Settings")]
        public float lerpSpeed = 5f;
        public bool hideIfFull = false;

        private CanvasGroup canvasGroup;

        private void Start()
        {
            canvasGroup = GetComponent<CanvasGroup>();
            if (stats != null)
            {
                stats.onTakeDamage.AddListener(OnTakeDamage);
            }
        }

        private void OnTakeDamage()
        {
            // Rung thanh máu
            if (uiPolish != null) uiPolish.PlayShake();

            // Rung màn hình nếu là Player nhận sát thương
            if (isPlayer && CameraShake.Instance != null)
            {
                CameraShake.Instance.Shake(0.2f, 0.3f);
            }
        }

        private void Update()
        {
            if (stats == null || healthFillImage == null) return;

            float targetFill = stats.currentHealth / stats.maxHealth;
            healthFillImage.fillAmount = Mathf.Lerp(healthFillImage.fillAmount, targetFill, Time.deltaTime * lerpSpeed);

            if (hideIfFull && canvasGroup != null)
            {
                canvasGroup.alpha = (targetFill >= 1f) ? 0f : 1f;
            }
        }
    }
}

