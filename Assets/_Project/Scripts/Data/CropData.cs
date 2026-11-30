using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using Farm.Core;

namespace Farm.Data
{
    /// <summary>Một giai đoạn phát triển. Giai đoạn cuối cùng là giai đoạn thu hoạch được.</summary>
    [Serializable]
    public struct GrowthStage
    {
        public string label;                  // Tên gợi nhớ: Seed, Sprout...
        public TileBase tile;                 // Ô hình hiển thị ở giai đoạn này
        [Min(1)] public int daysToNextStage;  // Số ngày (đã tưới) để sang giai đoạn kế
    }

    [CreateAssetMenu(menuName = "Farm/Crop", fileName = "Crop_")]
    public class CropData : ScriptableObject
    {
        [Header("Định danh")]
        [SerializeField] private string cropName;

        [Header("Mùa vụ")]
        [SerializeField] private Season growingSeasons = Season.Spring;

        [Header("Sinh trưởng")]
        [SerializeField] private List<GrowthStage> stages = new();
        [SerializeField] private bool requiresDailyWater = true;
        [Tooltip("Số ngày liền không tưới trước khi cây chết.")]
        [SerializeField, Min(0)] private int maxDaysWithoutWater = 2;

        [Header("Thu hoạch")]
        [SerializeField] private ProduceData harvestItem;
        [SerializeField] private Vector2Int harvestAmountRange = new(1, 1);

        [Header("Thu hoạch nhiều lần")]
        [SerializeField] private bool isRegrowable;
        [Tooltip("Sau khi hái, cây quay về giai đoạn số mấy (bắt đầu đếm từ 0).")]
        [SerializeField, Min(0)] private int regrowToStageIndex;

        public string CropName => cropName;
        public Season GrowingSeasons => growingSeasons;
        public IReadOnlyList<GrowthStage> Stages => stages;
        public bool RequiresDailyWater => requiresDailyWater;
        public int MaxDaysWithoutWater => maxDaysWithoutWater;
        public ProduceData HarvestItem => harvestItem;
        public bool IsRegrowable => isRegrowable;
        public int RegrowToStageIndex => regrowToStageIndex;
        public int HarvestableStageIndex => stages.Count - 1;

        public int TotalGrowDays
        {
            get
            {
                int total = 0;
                for (int i = 0; i < stages.Count - 1; i++)
                    total += stages[i].daysToNextStage;
                return total;
            }
        }

        public bool CanGrowIn(Season season) => (growingSeasons & season) != 0;

        public int RollHarvestAmount() =>
            UnityEngine.Random.Range(harvestAmountRange.x, harvestAmountRange.y + 1);

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (stages.Count < 2)
                Debug.LogWarning($"[{name}] Cần ít nhất 2 giai đoạn.", this);

            regrowToStageIndex = Mathf.Clamp(regrowToStageIndex, 0, Mathf.Max(0, stages.Count - 2));
            harvestAmountRange.x = Mathf.Max(1, harvestAmountRange.x);
            harvestAmountRange.y = Mathf.Max(harvestAmountRange.x, harvestAmountRange.y);
        }
#endif
    }
}