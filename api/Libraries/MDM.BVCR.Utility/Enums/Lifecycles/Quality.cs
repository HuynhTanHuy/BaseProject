using System.ComponentModel;

namespace MDM.BVCR.Utility.Enums.Lifecycles
{
    /// <summary>
    /// Đánh giá chất lượng
    /// </summary>
    public enum Quality
    {
        [Description("Tốt")]
        Excellent,
        [Description("Khá")]
        Good,
        [Description("Trung bình")]
        Average,
        [Description("Yếu kém")]
        Poor
    }
}
