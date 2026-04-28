using UnityEngine;
using UnityEngine.UI;
using TMPro;
using NRO_CNN.Core;

namespace NRO_CNN.UI
{
    public class ApertureUI : MonoBehaviour
    {
        [Header("References")]
        public CharacterStats stats;
        public Image essenceFillImage;
        public TextMeshProUGUI rankText;
        public TextMeshProUGUI essencePercentText;
        public UIPolish uiPolish;

        [Header("Aesthetics")]
        public float smoothSpeed = 5f;
        public bool enablePulse = true;
        public float pulseIntensity = 0.1f;
        public float pulseSpeed = 2f;

        private Color targetColor;
        private Vector3 initialScale;
        private CultivationRank lastRank;

        private void Start()
        {
            if (essenceFillImage != null)
                initialScale = essenceFillImage.transform.localScale;
            
            if (stats != null)
                lastRank = stats.currentRank;

            UpdateUI(true);
        }

        private void Update()
        {
            UpdateUI(false);
            if (enablePulse && uiPolish == null) HandlePulse();

            // Kiểm tra thăng cấp để phát hiệu ứng
            if (stats != null && stats.hasEssence && stats.currentRank != lastRank)
            {
                if (uiPolish != null) uiPolish.PlayFlash();
                lastRank = stats.currentRank;
            }
        }

        void UpdateUI(bool instant)
        {
            if (stats == null || !stats.hasEssence) return;

            // Update Fill Amount
            float fillGoal = stats.currentEssence / stats.maxEssence;
            essenceFillImage.fillAmount = instant ? fillGoal : Mathf.Lerp(essenceFillImage.fillAmount, fillGoal, Time.deltaTime * smoothSpeed);

            // Update Color based on Rank
            targetColor = stats.essenceColor;
            essenceFillImage.color = instant ? targetColor : Color.Lerp(essenceFillImage.color, targetColor, Time.deltaTime * smoothSpeed);

            // Update Text
            if (rankText != null)
            {
                rankText.text = GetRankName(stats.currentRank);
                rankText.color = essenceFillImage.color;
            }

            if (essencePercentText != null)
            {
                essencePercentText.text = $"{(fillGoal * 100f):F0}%";
            }
        }

        void HandlePulse()
        {
            float pulse = 1f + Mathf.Sin(Time.time * pulseSpeed) * pulseIntensity;
            essenceFillImage.transform.localScale = initialScale * pulse;
        }

        string GetRankName(CultivationRank rank)
        {
            switch (rank)
            {
                case CultivationRank.Rank1_GreenCopper: return "Rank 1: Green Copper";
                case CultivationRank.Rank2_RedSteel: return "Rank 2: Red Steel";
                case CultivationRank.Rank3_WhiteSilver: return "Rank 3: White Silver";
                case CultivationRank.Rank4_YellowGold: return "Rank 4: Yellow Gold";
                case CultivationRank.Rank5_PurpleCrystal: return "Rank 5: Purple Crystal";
                default: return "Unknown Rank";
            }
        }
    }
}

