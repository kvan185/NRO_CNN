using UnityEngine;
using UnityEngine.SceneManagement;

namespace NRO.MapSystem
{
    public class MapManager : MonoBehaviour
    {
        public static MapManager Instance;

        [Header("Trạng thái hiện tại")]
        public RegionData currentRegion;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        /// <summary>
        /// Chuyển đến một vùng mới
        /// </summary>
        public void TravelToRegion(RegionData targetRegion)
        {
            if (currentRegion == null)
            {
                LoadScene(targetRegion);
                return;
            }

            // Kiểm tra xem vùng đích có giáp ranh với vùng hiện tại không
            if (currentRegion.adjacentRegions.Contains(targetRegion))
            {
                LoadScene(targetRegion);
            }
            else
            {
                Debug.LogWarning($"Không thể đi từ {currentRegion.regionName} trực tiếp đến {targetRegion.regionName}!");
                // Ở đây bạn có thể hiển thị thông báo cho người chơi (UI)
            }
        }

        private void LoadScene(RegionData region)
        {
            currentRegion = region;
            Debug.Log($"Đang di chuyển đến: {region.regionName}");
            SceneManager.LoadScene(region.sceneName);
        }
    }
}
