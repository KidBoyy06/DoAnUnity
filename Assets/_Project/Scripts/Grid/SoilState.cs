namespace Farm.Tiles
{
    /// <summary>Trạng thái ô đất: Thường -> Đã cày -> Đã tưới.</summary>
    public enum SoilState
    {
        Normal,   // Cỏ thường, chưa cày
        Tilled,   // Đã cuốc
        Watered   // Đã tưới (sang ngày mới sẽ khô lại thành Tilled)
    }
}