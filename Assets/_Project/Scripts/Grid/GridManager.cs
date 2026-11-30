using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using Farm.Core;
using Farm.Climate;

namespace Farm.Tiles
{
    public class GridManager : MonoBehaviour
    {
        public static GridManager Instance { get; private set; }

        [Header("Các lớp bản đồ")]
        [SerializeField] private Grid grid;
        [SerializeField] private Tilemap groundMap;
        [SerializeField] private Tilemap plowingMap;
        [SerializeField] private Tilemap obstaclesMap;
        [SerializeField] private Tilemap interactionMap;

        [Header("Ô hình")]
        [SerializeField] private TileBase tilledTile;
        [SerializeField] private TileBase wateredTile;
        [Tooltip("Ô hiển thị con trỏ. Có thể để trống.")]
        [SerializeField] private TileBase cursorTile;

        // Chỉ lưu những ô đã bị thay đổi. Ô không có trong danh sách = Normal.
        private readonly Dictionary<Vector3Int, SoilState> soil = new();
        private Vector3Int lastCursorCell;
        private bool hasCursor;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        private void OnEnable() => GameEvents.OnNewDay += HandleNewDay;
        private void OnDisable() => GameEvents.OnNewDay -= HandleNewDay;
        private void OnDestroy() { if (Instance == this) Instance = null; }

        // ---------- Chuyển tọa độ ----------
        public Vector3Int WorldToCell(Vector3 worldPos) => grid.WorldToCell(worldPos);

        public Vector3Int GetMouseCell(Camera cam)
        {
            Vector3 world = cam.ScreenToWorldPoint(Input.mousePosition);
            world.z = 0f;
            return grid.WorldToCell(world);
        }
        /// <summary>Tọa độ thế giới của tâm một ô lưới.</summary>
        public Vector3 CellToWorldCenter(Vector3Int cell) => grid.GetCellCenterWorld(cell);

        // ---------- Truy vấn ----------
        public SoilState GetSoilState(Vector3Int cell) =>
            soil.TryGetValue(cell, out var s) ? s : SoilState.Normal;

        /// <summary>Ô có cỏ ở lớp Ground và không có vật cản mới được cuốc.</summary>
        public bool IsFarmable(Vector3Int cell) =>
            groundMap.HasTile(cell) && !obstaclesMap.HasTile(cell);

        // ---------- Hành động ----------
        public bool TryTill(Vector3Int cell)
        {
            if (!IsFarmable(cell) || GetSoilState(cell) != SoilState.Normal) return false;

            SetSoil(cell, SoilState.Tilled);
            GameEvents.RaiseTileTilled(cell);
            return true;
        }

        public bool TryWater(Vector3Int cell)
        {
            // Chỉ tưới được đất đã cày và chưa tưới.
            if (GetSoilState(cell) != SoilState.Tilled) return false;

            SetSoil(cell, SoilState.Watered);
            GameEvents.RaiseTileWatered(cell);
            return true;
        }

        // ---------- Nội bộ ----------
        private void SetSoil(Vector3Int cell, SoilState state)
        {
            soil[cell] = state;
            plowingMap.SetTile(cell, state == SoilState.Watered ? wateredTile : tilledTile);
        }

        /// <summary>Sang ngày mới: mọi ô đã tưới khô lại thành đã cày.</summary>
        private void HandleNewDay(int day, Season season, int year)
        {
            // 1) Đất đã tưới khô lại.
            foreach (var cell in new List<Vector3Int>(soil.Keys))
            {
                if (soil[cell] == SoilState.Watered)
                    SetSoil(cell, SoilState.Tilled);
            }

            // 2) Nếu hôm nay mưa thì tưới lại toàn bộ.
            if (WeatherManager.Instance != null && WeatherManager.Instance.IsRaining)
                WaterAllTilled();
        }

        private void WaterAllTilled()
        {
            foreach (var cell in new List<Vector3Int>(soil.Keys))
            {
                if (soil[cell] == SoilState.Tilled)
                    SetSoil(cell, SoilState.Watered);
            }
        }

        // ---------- Con trỏ ----------
        public void ShowCursor(Vector3Int cell)
        {
            if (cursorTile == null) return;
            if (hasCursor && cell == lastCursorCell) return;

            if (hasCursor) interactionMap.SetTile(lastCursorCell, null);
            interactionMap.SetTile(cell, cursorTile);
            lastCursorCell = cell;
            hasCursor = true;
        }
        public void HideCursor()
        {
            if (!hasCursor) return;
            interactionMap.SetTile(lastCursorCell, null);
            hasCursor = false;
        }
        public IEnumerable<KeyValuePair<Vector3Int, SoilState>> AllSoil => soil;

        public void ClearAllSoil()
        {
            soil.Clear();
            plowingMap.ClearAllTiles();
        }

        public void RestoreSoil(Vector3Int cell, SoilState state)
        {
            if (state == SoilState.Normal) return;
            SetSoil(cell, state);
        }
        public bool HasObstacle(Vector3Int cell) => obstaclesMap.HasTile(cell);

        public void SetObstacle(Vector3Int cell, TileBase tile) => obstaclesMap.SetTile(cell, tile);
        public TileBase GetObstacleTile(Vector3Int cell) => obstaclesMap.GetTile(cell);
    }
}