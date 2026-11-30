using UnityEngine;
using Farm.Core;

namespace Farm.Shop
{
    /// <summary>Lưu số tiền của người chơi. Chỉ biết về tiền, phát sự kiện khi thay đổi.</summary>
    public class MoneyManager : MonoBehaviour
    {
        public static MoneyManager Instance { get; private set; }

        [SerializeField, Min(0)] private int startingMoney = 500;

        public int Money { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            Money = startingMoney;
        }

        private void Start() => GameEvents.RaiseMoneyChanged(Money);
        private void OnDestroy() { if (Instance == this) Instance = null; }

        public void Add(int amount)
        {
            if (amount <= 0) return;
            Money += amount;
            GameEvents.RaiseMoneyChanged(Money);
        }

        /// <summary>Trừ tiền nếu đủ. Trả về false nếu không đủ.</summary>
        public bool TrySpend(int amount)
        {
            if (amount < 0 || Money < amount) return false;
            Money -= amount;
            GameEvents.RaiseMoneyChanged(Money);
            return true;
        }
        public void SetMoney(int value)
        {
            Money = Mathf.Max(0, value);
            GameEvents.RaiseMoneyChanged(Money);
        }
    }
}