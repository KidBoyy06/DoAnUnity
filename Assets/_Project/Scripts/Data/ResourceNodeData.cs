using UnityEngine;
using UnityEngine.Tilemaps;

namespace Farm.Data
{
    /// <summary>Định nghĩa một loại vật cản phá được: cây, đá...</summary>
    [CreateAssetMenu(menuName = "Farm/Resource Node", fileName = "Node_")]
    public class ResourceNodeData : ScriptableObject
    {
        [SerializeField] private TileBase tile;
        [SerializeField] private ToolType requiredTool = ToolType.Axe;
        [SerializeField, Min(1)] private int hitsToBreak = 3;
        [SerializeField] private ItemData dropItem;
        [SerializeField] private Vector2Int dropAmountRange = new(2, 4);

        public TileBase Tile => tile;
        public ToolType RequiredTool => requiredTool;
        public int HitsToBreak => hitsToBreak;
        public ItemData DropItem => dropItem;
        public int RollDrop() => Random.Range(dropAmountRange.x, dropAmountRange.y + 1);
    }
}