using System.ComponentModel;

namespace MDM.BVCR.Utility.Enums.Equipments
{
    /// <summary>
    /// Tình trạng vật tư không tiêu hao
    /// </summary>
    public enum MaterialCondition
    {
        [Description("Mới")]
        New,

        [Description("Sử dụng bình thường")]
        Normal,

        [Description("Hư hỏng")]
        Damaged
    }
}
