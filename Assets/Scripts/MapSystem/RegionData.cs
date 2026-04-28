using System.Collections.Generic;
using UnityEngine;

namespace NRO.MapSystem
{
    [CreateAssetMenu(fileName = "NewRegion", menuName = "NRO/Map/Region Data")]
    public class RegionData : ScriptableObject
    {
        [Header("Thông tin cơ bản")]
        public int regionID;
        public string regionName;
        [TextArea] public string description;

        [Header("Cấu trúc bản đồ")]
        public string sceneName; // Tên Scene tương ứng trong Unity
        public List<RegionData> adjacentRegions; // Danh sách các vùng giáp ranh

        [Header("Hình ảnh")]
        public Sprite mapIcon;
    }
}
