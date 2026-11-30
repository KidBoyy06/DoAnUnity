using UnityEngine;
using Farm.Core;

namespace Farm.Player
{
    /// <summary>Thể lực của nhân vật. Hồi đầy khi sang ngày mới.</summary>
    public class StaminaSystem : MonoBehaviour
    {
        public static StaminaSystem Instance { get; private set; }

        [SerializeField, Min(1)] private float maxStamina = 100f;

        public float Current { get; private set; }
        public float Max => maxStamina;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            Current = maxStamina;
        }

        private void OnEnable() => GameEvents.OnNewDay += HandleNewDay;
        private void OnDisable() => GameEvents.OnNewDay -= HandleNewDay;
        private void OnDestroy() { if (Instance == this) Instance = null; }

        private void Start() => GameEvents.RaiseStaminaChanged(Current, maxStamina);

        public bool HasEnough(float amount) => Current >= amount;

        public bool TryConsume(float amount)
        {
            if (!HasEnough(amount)) return false;
            Current -= amount;
            GameEvents.RaiseStaminaChanged(Current, maxStamina);
            return true;
        }

        public void Restore(float amount)
        {
            Current = Mathf.Min(maxStamina, Current + amount);
            GameEvents.RaiseStaminaChanged(Current, maxStamina);
        }

        private void HandleNewDay(int day, Season season, int year)
        {
            Current = maxStamina;
            GameEvents.RaiseStaminaChanged(Current, maxStamina);
        }
        public void SetCurrent(float value)
        {
            Current = Mathf.Clamp(value, 0f, maxStamina);
            GameEvents.RaiseStaminaChanged(Current, maxStamina);
        }
    }
}