using System;
using Farm.Data;

namespace Farm.Crops
{
    /// <summary>Trạng thái của MỘT cây đang trồng (thay đổi mỗi ngày). Không phải ScriptableObject.</summary>
    [Serializable]
    public class CropState
    {
        public CropData Data;
        public int StageIndex;
        public int DaysInCurrentStage;
        public int DaysWithoutWater;

        public CropState(CropData data)
        {
            Data = data;
            StageIndex = 0;
        }

        public bool IsHarvestable => StageIndex >= Data.HarvestableStageIndex;
    }
}