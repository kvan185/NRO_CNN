using UnityEngine;

namespace NRO_CNN.UI
{
    public class Billboard : MonoBehaviour
    {
        private void LateUpdate()
        {
            // Luôn giữ UI quay về phía Camera (không bị xoay theo nhân vật)
            transform.rotation = Quaternion.identity;
        }
    }
}
