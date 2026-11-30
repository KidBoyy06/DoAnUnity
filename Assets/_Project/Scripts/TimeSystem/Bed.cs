using UnityEngine;
using Farm.Core;

namespace Farm.TimeSystem
{
    public class Bed : MonoBehaviour, IInteractable
    {
        public string Prompt => "Bấm E để ngủ";

        public void Interact()
        {
            if (SleepController.Instance != null)
                SleepController.Instance.Sleep();
        }
    }
}