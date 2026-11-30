using UnityEngine;

namespace Farm.Data
{
    public enum ToolType { Hoe, WateringCan, Axe, Sickle, Pickaxe }

    [CreateAssetMenu(menuName = "Farm/Items/Tool", fileName = "Tool_")]
    public class ToolData : ItemData
    {
        [Header("Công cụ")]
        [SerializeField] private ToolType toolType;
        [SerializeField, Min(0)] private float staminaCost = 2f;
        [Tooltip("Thời gian chờ giữa 2 lần dùng (giây).")]
        [SerializeField, Min(0.05f)] private float useCooldown = 0.4f;
        [Tooltip("Cấp công cụ, dùng cho nâng cấp sau này.")]
        [SerializeField, Min(1)] private int tier = 1;

        public ToolType ToolType => toolType;
        public float StaminaCost => staminaCost;
        public float UseCooldown => useCooldown;
        public int Tier => tier;

        public override ItemCategory Category => ItemCategory.Tool;
    }
}