using UnityEngine;

namespace NRO.MapSystem
{
    [RequireComponent(typeof(BoxCollider2D))]
    public class MapGateway : MonoBehaviour
    {
        [Header("Điểm đến")]
        public RegionData targetRegion;

        private void OnTriggerEnter2D(Collider2D collision)
        {
            // Kiểm tra nếu là Player
            if (collision.CompareTag("Player"))
            {
                if (MapManager.Instance != null && targetRegion != null)
                {
                    MapManager.Instance.TravelToRegion(targetRegion);
                }
            }
        }

        private void OnDrawGizmos()
        {
            // Vẽ để dễ nhìn trong Editor
            Gizmos.color = Color.green;
            BoxCollider2D box = GetComponent<BoxCollider2D>();
            Gizmos.DrawWireCube(transform.position, box.size);
        }
    }
}
