using System.ComponentModel;

namespace MDM.BVCR.Utility.Enums.Lifecycles
{
    /// <summary>
    /// Mức độ cấp thiết
    /// </summary>
    public enum UrgencyLevel
    {
        [Description("Khẩn cấp")]
        Level1,
        [Description("Có thể sử dụng tạm")]
        Level2,
        [Description("Có thiết bị thay thế tạm thời")]
        Level3
    }
}
