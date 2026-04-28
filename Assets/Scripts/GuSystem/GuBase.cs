using UnityEngine;

namespace NRO_CNN.GuSystem
{
    public enum GuType { Melee, Projectile, AOE, Buff }

    public abstract class GuBase : ScriptableObject
    {
        public string guName;
        public int rank = 1;
        public float essenceCost = 10f;
        public float cooldown = 1f;
        public Sprite icon;
        [TextArea] public string description;

        [Header("Combat Stats")]
        public GuType guType;
        public float damage = 10f;
        public float attackRange = 2f;

        // The logic for when the Gu is activated
        public abstract void Activate(GameObject user);
    }
}
