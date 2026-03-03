using System.ComponentModel;

namespace MDM.BVCR.Utility.Enums.Equipments
{
    /// <summary>
    /// Tình trạng thiết bị
    /// </summary>
    public enum EquipmentCondition
    {
        [Description("Mới")]
        Condition1,
        [Description("Bình thường")]
        Condition2,
        [Description("Hư hỏng hoạt động tạm")]
        Condition3,
        [Description("Hư hỏng ngừng hoạt động")]
        Condition4
    }
}
