using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using Farm.Core;
using Farm.Data;
using Farm.Tiles;
using Farm.TimeSystem;
using Farm.Inventory;

namespace Farm.Crops
{
    /// <summary>
    /// Quản lý mọi cây đang trồng. Chỉ biết về cây:
    /// - Hỏi GridManager về trạng thái đất (đã tưới chưa).
    /// - Nghe sự kiện thời gian để cho cây lớn / chết.
    /// </summary>
    public class CropManager : MonoBehaviour
    {
        public static CropManager Instance { get; private set; }

        [SerializeField] private Tilemap cropsMap;

        // Mỗi ô có tối đa một cây.
        private readonly Dictionary<Vector3Int, CropState> crops = new();

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        private void OnEnable()
        {
            GameEvents.OnDayEnding += HandleDayEnding;
            GameEvents.OnSeasonChanged += HandleSeasonChanged;
        }

        private void OnDisable()
        {
            GameEvents.OnDayEnding -= HandleDayEnding;
            GameEvents.OnSeasonChanged -= HandleSeasonChanged;
        }

        private void OnDestroy() { if (Instance == this) Instance = null; }

        public bool HasCrop(Vector3Int cell) => crops.ContainsKey(cell);

        // ---------- Gieo hạt ----------
        public bool TryPlant(Vector3Int cell, SeedData seed)
        {
            if (seed == null || seed.CropToPlant == null) { Debug.Log("Hạt giống chưa gắn cây."); return false; }
            if (HasCrop(cell)) { Debug.Log("Ô này đã có cây."); return false; }

            var soil = GridManager.Instance.GetSoilState(cell);
            if (soil == SoilState.Normal) { Debug.Log("Phải cuốc đất trước."); return false; }

            var crop = seed.CropToPlant;
            if (!crop.CanGrowIn(TimeManager.Instance.CurrentSeason))
            {
                Debug.Log($"{crop.CropName} không trồng được vào mùa {TimeManager.Instance.CurrentSeason}.");
                return false;
            }

            var state = new CropState(crop);
            crops[cell] = state;
            Render(cell, state);
            GameEvents.RaiseCropPlanted(cell);
            return true;
        }

        // ---------- Thu hoạch ----------
        public bool TryHarvest(Vector3Int cell)
        {
            if (!crops.TryGetValue(cell, out var state))
            {
                Debug.Log($"Ô {cell}: không có cây.");
                return false;
            }

            if (!state.IsHarvestable)
            {
                Debug.Log($"Ô {cell}: cây chưa chín (giai đoạn {state.StageIndex + 1}/{state.Data.Stages.Count}, đã {state.DaysInCurrentStage} ngày trong giai đoạn này).");
                return false;
            }

            var data = state.Data;
            int amount = data.RollHarvestAmount();
            int leftover = InventoryManager.Instance.AddItem(data.HarvestItem, amount);
            Debug.Log($"Thu hoạch {amount - leftover} x {data.HarvestItem.DisplayName}" +
                      (leftover > 0 ? $" (túi đầy, mất {leftover})" : ""));

            if (data.IsRegrowable)
            {
                state.StageIndex = data.RegrowToStageIndex;
                state.DaysInCurrentStage = 0;
                Render(cell, state);
            }
            else
            {
                RemoveCrop(cell);
            }

            GameEvents.RaiseCropHarvested(cell);
            return true;
        }
        /// <summary>Chỉ để thử: cho cây ở ô này chín ngay.</summary>
        public void DebugRipen(Vector3Int cell)
        {
            if (!crops.TryGetValue(cell, out var state)) return;
            state.StageIndex = state.Data.HarvestableStageIndex;
            Render(cell, state);
        }

        // ---------- Sự kiện thời gian ----------
        /// <summary>
        /// Chạy TRƯỚC khi đất khô (GridManager làm khô ở OnNewDay),
        /// nên lúc này đất còn giữ trạng thái "đã tưới" của ngày vừa qua.
        /// </summary>
        private void HandleDayEnding()
        {
            foreach (var cell in new List<Vector3Int>(crops.Keys))
            {
                var state = crops[cell];
                var data = state.Data;
                bool watered = GridManager.Instance.GetSoilState(cell) == SoilState.Watered;

                if (data.RequiresDailyWater && !watered)
                {
                    state.DaysWithoutWater++;
                    if (state.DaysWithoutWater > data.MaxDaysWithoutWater)
                        RemoveCrop(cell); // héo chết
                    continue;
                }

                state.DaysWithoutWater = 0;
                if (state.IsHarvestable) continue; // đã chín thì đứng yên

                state.DaysInCurrentStage++;
                if (state.DaysInCurrentStage >= data.Stages[state.StageIndex].daysToNextStage)
                {
                    state.StageIndex++;
                    state.DaysInCurrentStage = 0;
                    Render(cell, state);
                }
            }
        }

        private void HandleSeasonChanged(Season newSeason)
        {
            foreach (var cell in new List<Vector3Int>(crops.Keys))
                if (!crops[cell].Data.CanGrowIn(newSeason))
                    RemoveCrop(cell); // sai mùa thì héo
        }

        // ---------- Nội bộ ----------
        private void Render(Vector3Int cell, CropState state) =>
            cropsMap.SetTile(cell, state.Data.Stages[state.StageIndex].tile);

        private void RemoveCrop(Vector3Int cell)
        {
            crops.Remove(cell);
            cropsMap.SetTile(cell, null);
        }
        public IEnumerable<KeyValuePair<Vector3Int, CropState>> AllCrops => crops;

        public void ClearAllCrops()
        {
            crops.Clear();
            cropsMap.ClearAllTiles();
        }

        public void RestoreCrop(Vector3Int cell, CropData data, int stage, int daysInStage, int daysWithoutWater)
        {
            if (data == null || data.Stages.Count == 0) return;
            var state = new CropState(data)
            {
                StageIndex = Mathf.Clamp(stage, 0, data.HarvestableStageIndex),
                DaysInCurrentStage = daysInStage,
                DaysWithoutWater = daysWithoutWater
            };
            crops[cell] = state;
            Render(cell, state);
        }
    }
}