using UnityEngine;
using UnityEngine.UI;
using TMPro;
using NRO_CNN.Core;
using System.Collections;

namespace NRO_CNN.UI
{
    public class PlayerHUD : MonoBehaviour
    {
        [Header("Player Reference")]
        public CharacterStats playerStats;

        [Header("HP UI Elements")]
        public Image hpFillImage;
        public TextMeshProUGUI hpText;

        [Header("CN UI Elements")]
        public Image cnFillImage;
        public TextMeshProUGUI cnText;
        public TextMeshProUGUI rankText;

        [Header("Aesthetics")]
        public float lerpSpeed = 10f;
        public float shakeIntensity = 5f;
        
        private Vector3 originalPos;

        private void Start()
        {
            originalPos = transform.localPosition;
            FindPlayer();

            if (playerStats != null)
            {
                // Đăng ký sự kiện rung khi dính dame
                playerStats.onTakeDamage.AddListener(ShakeHUD);
            }
        }

        private void FindPlayer()
        {
            if (playerStats == null)
            {
                GameObject player = GameObject.FindGameObjectWithTag("Player");
                if (player != null)
                {
                    playerStats = player.GetComponent<CharacterStats>();
                    playerStats.onTakeDamage.AddListener(ShakeHUD);
                }
            }
        }

        public void ShakeHUD()
        {
            StopAllCoroutines();
            StartCoroutine(ShakeRoutine());
        }

        private IEnumerator ShakeRoutine()
        {
            float elapsed = 0f;
            float duration = 0.2f;

            while (elapsed < duration)
            {
                transform.localPosition = originalPos + (Vector3)Random.insideUnitCircle * shakeIntensity;
                elapsed += Time.deltaTime;
                yield return null;
            }

            transform.localPosition = originalPos;
        }

        private void Update()
        {
            if (playerStats == null)
            {
                FindPlayer();
                return;
            }

            UpdateHP();
            UpdateCN();
        }

        private void UpdateHP()
        {
            float targetHP = playerStats.currentHealth / playerStats.maxHealth;
            
            if (hpFillImage != null)
            {
                if (hpFillImage.type != Image.Type.Filled) hpFillImage.type = Image.Type.Filled;
                hpFillImage.fillMethod = Image.FillMethod.Horizontal;
                hpFillImage.fillOrigin = (int)Image.OriginHorizontal.Left;

                // THỬ NGHIỆM: Gán trực tiếp không dùng Lerp để xem thanh máu có nhúc nhích không
                hpFillImage.fillAmount = targetHP; 
                hpFillImage.color = targetHP > 0.3f ? Color.red : new Color(1f, 0.2f, 0f);
            }
            
            if (hpText != null)
            {
                hpText.text = $"{Mathf.CeilToInt(playerStats.currentHealth)} / {Mathf.CeilToInt(playerStats.maxHealth)}";
            }
        }


        private void UpdateCN()
        {
            if (!playerStats.hasEssence) return;

            float targetCN = playerStats.currentEssence / playerStats.maxEssence;
            if (cnFillImage != null)
            {
                // ÉP KIỂU HIỂN THỊ NGANG
                if (cnFillImage.type != Image.Type.Filled) cnFillImage.type = Image.Type.Filled;
                cnFillImage.fillMethod = Image.FillMethod.Horizontal;
                cnFillImage.fillOrigin = (int)Image.OriginHorizontal.Left;

                cnFillImage.fillAmount = Mathf.Lerp(cnFillImage.fillAmount, targetCN, Time.deltaTime * lerpSpeed);
                cnFillImage.color = playerStats.essenceColor; 
            }
            
            if (cnText != null)
                cnText.text = $"{Mathf.CeilToInt(playerStats.currentEssence)} / {Mathf.CeilToInt(playerStats.maxEssence)}";

            if (rankText != null)
            {
                rankText.text = GetRankName(playerStats.currentRank);
                rankText.color = playerStats.essenceColor;
            }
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
