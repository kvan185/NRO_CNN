using UnityEngine;
using UnityEngine.UI;
using System.Collections;

namespace NRO_CNN.UI
{
    public class UIPolish : MonoBehaviour
    {
        [Header("Pulse Effect")]
        public bool pulseOnStart = true;
        public float pulseSpeed = 2f;
        public float pulseAmount = 0.05f;

        [Header("Shake Effect")]
        public float shakeDuration = 0.5f;
        public float shakeAmount = 5f;

        [Header("Glow/Flash Effect")]
        public Color flashColor = Color.white;
        public float flashDuration = 0.3f;

        private Vector3 initialScale;
        private Vector3 initialPosition;
        private Image targetImage;
        private Color initialColor;

        private void Awake()
        {
            initialScale = transform.localScale;
            initialPosition = transform.localPosition;
            targetImage = GetComponent<Image>();
            if (targetImage != null) initialColor = targetImage.color;
        }

        private void Update()
        {
            if (pulseOnStart)
            {
                float s = 1f + Mathf.Sin(Time.time * pulseSpeed) * pulseAmount;
                transform.localScale = initialScale * s;
            }
        }

        // Gọi hàm này khi nhân vật bị mất máu hoặc hết năng lượng
        public void PlayShake()
        {
            StartCoroutine(ShakeCoroutine());
        }

        // Gọi hàm này khi nhân vật thăng cấp (Rank up)
        public void PlayFlash()
        {
            if (targetImage != null) StartCoroutine(FlashCoroutine());
        }

        private IEnumerator ShakeCoroutine()
        {
            float elapsed = 0f;
            while (elapsed < shakeDuration)
            {
                float x = Random.Range(-1f, 1f) * shakeAmount;
                float y = Random.Range(-1f, 1f) * shakeAmount;
                transform.localPosition = new Vector3(initialPosition.x + x, initialPosition.y + y, initialPosition.z);
                elapsed += Time.deltaTime;
                yield return null;
            }
            transform.localPosition = initialPosition;
        }

        private IEnumerator FlashCoroutine()
        {
            targetImage.color = flashColor;
            float elapsed = 0f;
            while (elapsed < flashDuration)
            {
                targetImage.color = Color.Lerp(flashColor, initialColor, elapsed / flashDuration);
                elapsed += Time.deltaTime;
                yield return null;
            }
            targetImage.color = initialColor;
        }
    }
}
