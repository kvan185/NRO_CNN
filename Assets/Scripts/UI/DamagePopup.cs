using UnityEngine;
using TMPro;

namespace NRO_CNN.UI
{
    public class DamagePopup : MonoBehaviour
    {
        public TextMeshPro textMesh;
        public float lifetime = 1f;
        public float moveSpeed = 1f;
        public Color damageColor = Color.red;

        public void Setup(float damageAmount)
        {
            if (textMesh == null) textMesh = GetComponent<TextMeshPro>();
            
            textMesh.text = damageAmount.ToString();
            textMesh.color = damageColor;
            
            // Randomize position slightly
            transform.position += new Vector3(Random.Range(-0.5f, 0.5f), 0, 0);
            
            Destroy(gameObject, lifetime);
        }

        private void Update()
        {
            // Float up and fade out
            transform.position += Vector3.up * moveSpeed * Time.deltaTime;
            
            Color c = textMesh.color;
            c.a -= (1f / lifetime) * Time.deltaTime;
            textMesh.color = c;
        }
    }
}
