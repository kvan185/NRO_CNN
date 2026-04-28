using UnityEngine;
using UnityEngine.UI;
using TMPro;
using NRO_CNN.Core;

namespace NRO_CNN.UI
{
    public class TargetHUD : MonoBehaviour
    {
        public static TargetHUD Instance;

        [Header("UI Elements")]
        public CanvasGroup canvasGroup;
        public Image hpFillImage;
        public TextMeshProUGUI hpText;
        public Image cnFillImage;
        public TextMeshProUGUI cnText;
        public TextMeshProUGUI rankText;

        [Header("Settings")]
        public float displayDuration = 5f;
        public float lerpSpeed = 10f;

        private CharacterStats currentTarget;
        private float lastInteractionTime;

        private void Awake()
        {
            Instance = this;
            if (canvasGroup != null) canvasGroup.alpha = 0;
        }

        public void SetTarget(GameObject targetObj)
        {
            if (targetObj == null) return;
            
            CharacterStats stats = targetObj.GetComponent<CharacterStats>();
            if (stats != null)
            {
                currentTarget = stats;
                lastInteractionTime = Time.time;
                
                // Hiện khung UI ngay lập tức
                gameObject.SetActive(true);
                if (canvasGroup != null) 
                {
                    canvasGroup.alpha = 1;
                    canvasGroup.interactable = true;
                    canvasGroup.blocksRaycasts = true;
                }
            }
        }


        private void Update()
        {
            if (currentTarget == null)
            {
                HideHUD();
                return;
            }

            UpdateUI();

            if (Time.time > lastInteractionTime + displayDuration || currentTarget.currentHealth <= 0)
            {
                HideHUD();
                if (currentTarget.currentHealth <= 0) currentTarget = null;
            }
        }

        void UpdateUI()
        {
            float hpTarget = currentTarget.currentHealth / currentTarget.maxHealth;
            if (hpFillImage != null)
                hpFillImage.fillAmount = Mathf.Lerp(hpFillImage.fillAmount, hpTarget, Time.deltaTime * lerpSpeed);
            
            if (hpText != null)
                hpText.text = $"{Mathf.CeilToInt(currentTarget.currentHealth)} / {Mathf.CeilToInt(currentTarget.maxHealth)}";

            if (currentTarget.hasEssence)
            {
                if (cnFillImage != null)
                {
                    cnFillImage.gameObject.SetActive(true);
                    float cnTarget = currentTarget.currentEssence / currentTarget.maxEssence;
                    cnFillImage.fillAmount = Mathf.Lerp(cnFillImage.fillAmount, cnTarget, Time.deltaTime * lerpSpeed);
                    cnFillImage.color = currentTarget.essenceColor;
                }
                
                if (cnText != null)
                {
                    cnText.gameObject.SetActive(true);
                    cnText.text = $"{Mathf.CeilToInt(currentTarget.currentEssence)} / {Mathf.CeilToInt(currentTarget.maxEssence)}";
                }

                if (rankText != null)
                {
                    rankText.gameObject.SetActive(true);
                    rankText.text = GetRankName(currentTarget.currentRank);
                    rankText.color = currentTarget.essenceColor;
                }
            }
            else
            {
                if (cnFillImage != null) cnFillImage.gameObject.SetActive(false);
                if (cnText != null) cnText.gameObject.SetActive(false);
                if (rankText != null) rankText.gameObject.SetActive(false);
            }
        }

        void HideHUD()
        {
            if (canvasGroup != null && canvasGroup.alpha > 0)
                canvasGroup.alpha = Mathf.Lerp(canvasGroup.alpha, 0, Time.deltaTime * lerpSpeed);
        }

        string GetRankName(CultivationRank rank)
        {
            switch (rank)
            {
                case CultivationRank.Rank1_GreenCopper: return "Rank 1";
                case CultivationRank.Rank2_RedSteel: return "Rank 2";
                case CultivationRank.Rank3_WhiteSilver: return "Rank 3";
                case CultivationRank.Rank4_YellowGold: return "Rank 4";
                case CultivationRank.Rank5_PurpleCrystal: return "Rank 5";
                default: return "Rank ?";
            }
        }
    }
}
