using System;

namespace Farm.Core
{
    /// <summary>
    /// Dùng [Flags] để một cây có thể hợp nhiều mùa (VD: Spring | Summer).
    /// Trong Inspector Unity hiển thị dạng dropdown multi-select.
    /// </summary>
    [Flags]
    public enum Season
    {
        None = 0,
        Spring = 1 << 0,
        Summer = 1 << 1,
        Autumn = 1 << 2,
        Winter = 1 << 3,
        All = Spring | Summer | Autumn | Winter
    }
}