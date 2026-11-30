using UnityEngine;

namespace Farm.Data
{
    [CreateAssetMenu(menuName = "Farm/Items/Produce", fileName = "Produce_")]
    public class ProduceData : ItemData
    {
        [Header("Nông sản")]
        [SerializeField] private bool isEdible;
        [SerializeField, Min(0)] private float staminaRestore;

        public bool IsEdible => isEdible;
        public float StaminaRestore => staminaRestore;
        public override ItemCategory Category => ItemCategory.Produce;
    }
}