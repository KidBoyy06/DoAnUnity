using System;
using System.Collections.Generic;

namespace Farm.Save
{
    [Serializable]
    public class SaveData
    {
        public int version = 1;

        // Thời gian
        public int year, seasonIndex, day, hour, minute;

        // Nhân vật
        public float stamina;
        public int weather;
        public int money;
        public float playerX, playerY;

        // Túi đồ
        public int selectedSlot;
        public List<SlotSave> slots = new();

        // Thế giới
        public List<SoilSave> soil = new();
        public List<CropSave> crops = new();
    }

    [Serializable] public class SlotSave { public int index; public string itemName; public int count; }
    [Serializable] public class SoilSave { public int x, y; public int state; }
    [Serializable] public class CropSave { public int x, y; public string cropName; public int stage, daysInStage, daysWithoutWater; }
}