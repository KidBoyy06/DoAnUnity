using UnityEngine;

namespace Farm.Data
{
    [CreateAssetMenu(menuName = "Farm/Items/Seed", fileName = "Seed_")]
    public class SeedData : ItemData
    {
        [Header("Hạt giống")]
        [SerializeField] private CropData cropToPlant;

        public CropData CropToPlant => cropToPlant;
        public override ItemCategory Category => ItemCategory.Seed;
    }
}