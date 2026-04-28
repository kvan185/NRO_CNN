using UnityEngine;

namespace NRO_CNN.GuSystem
{
    [CreateAssetMenu(fileName = "NewMoonbladeGu", menuName = "Gu System/Moonblade Gu")]
    public class MoonbladeGu : GuBase
    {
        public GameObject projectilePrefab;
        public float speed = 10f;

        public override void Activate(GameObject user)
        {
            // Tính toán hướng nhìn (NRO style: scale.x > 0 là phải, < 0 là trái)
            float dir = user.transform.localScale.x > 0 ? 1 : -1;
            
            // Sinh đạn lệch ra phía trước mặt 1.5m và cao 0.8m (ngang ngực)
            Vector3 spawnOffset = new Vector3(dir * 1.5f, 0.8f, 0); 
            GameObject go = Instantiate(projectilePrefab, user.transform.position + spawnOffset, Quaternion.identity);
            
            // Set damage on projectile if it has ProjectileLogic
            var projLogic = go.GetComponent<NRO_CNN.Projectiles.ProjectileLogic>();

            if (projLogic != null)
            {
                string target = user.CompareTag("Player") ? "Enemy" : "Player";
                projLogic.Setup(user, target, this.damage);
            }

            // Movement logic
            Rigidbody2D rb = go.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                // Sử dụng lại biến 'dir' đã tính ở trên
                rb.linearVelocity = new Vector2(dir * speed, 0);
                
                // Quay mặt viên đạn về hướng bay
                go.transform.localScale = new Vector3(dir * Mathf.Abs(go.transform.localScale.x), go.transform.localScale.y, go.transform.localScale.z);
                
                Debug.Log($"[MoonbladeGu] Projectile fired by {user.name}! Speed: {speed}");
            }

            else
            {
                Debug.LogError($"[MoonbladeGu] ERROR: {projectilePrefab.name} is missing Rigidbody2D! Projectile won't move.");
            }

            // Tự hủy sau 5 giây hoặc sau khi bay hết tầm (tùy cái nào đến trước)
            Destroy(go, 5f);
        }
    }
}
