using UnityEngine;
using NRO_CNN.Core;

namespace NRO_CNN.Player
{
    public class AuraController : MonoBehaviour
    {
        [Header("References")]
        public CharacterStats stats;
        public ParticleSystem auraParticles;
        
        [Header("Aura Settings")]
        public float colorLerpSpeed = 5f;
        [Range(1f, 5f)]
        public float intensityMultiplier = 2.0f; // Làm màu rực rỡ để kích hoạt Bloom
        public float alphaAmount = 0.5f;

        private ParticleSystem.MainModule mainModule;

        private void Start()
        {
            if (auraParticles != null)
            {
                mainModule = auraParticles.main;
            }
            
            if (stats == null)
            {
                stats = GetComponentInParent<CharacterStats>();
            }

            if (auraParticles == null)
            {
                auraParticles = GetComponent<ParticleSystem>();
                if (auraParticles != null) mainModule = auraParticles.main;
            }
        }

        private void Update()
        {
            if (stats == null || auraParticles == null || !stats.hasEssence) return;

            // Tính toán màu mục tiêu dựa trên Rank hiện tại
            Color baseColor = stats.essenceColor;
            
            // Tạo màu HDR bằng cách nhân với cường độ (Intensity)
            Color targetColor = baseColor * intensityMultiplier;
            targetColor.a = alphaAmount;

            // Chuyển màu mượt mà
            mainModule.startColor = Color.Lerp(mainModule.startColor.color, targetColor, Time.deltaTime * colorLerpSpeed);
        }
    }
}

