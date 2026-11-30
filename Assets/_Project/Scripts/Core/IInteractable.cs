namespace Farm.Core
{
    /// <summary>Vật thể mà nhân vật có thể bấm E để tương tác (giường, cửa, rương...).</summary>
    public interface IInteractable
    {
        string Prompt { get; }   // Dòng chữ gợi ý, VD: "Bấm E để ngủ"
        void Interact();
    }
}