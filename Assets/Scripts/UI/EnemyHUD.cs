using UnityEngine;
using UnityEngine.UI;
using NRO_CNN.Core;

namespace NRO_CNN.UI
{
    public class EnemyHUD : MonoBehaviour
    {
        [Header("References")]
        public CharacterStats stats;
        public Image hpFillImage;
        public Image cnFillImage;
        public CanvasGroup canvasGroup;

        [Header("Settings")]
        public float lerpSpeed = 5f;
        public bool hideIfFull = true;
        public bool faceCamera = true;

        private void Start()
        {
            if (stats == null) stats = GetComponentInParent<CharacterStats>();
            if (canvasGroup == null) canvasGroup = GetComponent<CanvasGroup>();
        }

        private void Update()
        {
            if (stats == null) return;

            UpdateBars();
            HandleVisibility();
            if (faceCamera) HandleBillboard();
        }

        void UpdateBars()
        {
            // HP
            if (hpFillImage != null)
            {
                float hpTarget = stats.currentHealth / stats.maxHealth;
                hpFillImage.fillAmount = Mathf.Lerp(hpFillImage.fillAmount, hpTarget, Time.deltaTime * lerpSpeed);
            }

            // CN
            if (cnFillImage != null)
            {
                if (stats.hasEssence)
                {
                    cnFillImage.gameObject.SetActive(true);
                    float cnTarget = stats.currentEssence / stats.maxEssence;
                    cnFillImage.fillAmount = Mathf.Lerp(cnFillImage.fillAmount, cnTarget, Time.deltaTime * lerpSpeed);
                    cnFillImage.color = stats.essenceColor;
                }
                else
                {
                    cnFillImage.gameObject.SetActive(false);
                }
            }
        }

        void HandleVisibility()
        {
            if (hideIfFull && canvasGroup != null)
            {
                bool isFull = stats.currentHealth >= stats.maxHealth;
                canvasGroup.alpha = Mathf.Lerp(canvasGroup.alpha, isFull ? 0f : 1f, Time.deltaTime * lerpSpeed);
            }
        }

        void HandleBillboard()
        {
            // Đảm bảo UI luôn hướng về phía Camera và không bị lật khi quái Flip
            transform.rotation = Quaternion.identity;
            
            // Nếu con quái bị Scale âm (để quay mặt), ta phải bù lại Scale cho UI
            float parentScaleX = transform.parent.localScale.x;
            transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x) * Mathf.Sign(parentScaleX), transform.localScale.y, transform.localScale.z);
            
            // Một cách đơn giản hơn để chống lật UI:
            if (parentScaleX < 0) 
                transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
            else
                transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        }
    }
}
