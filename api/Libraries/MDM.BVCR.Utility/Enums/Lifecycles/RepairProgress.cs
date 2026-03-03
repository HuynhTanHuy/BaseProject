using System.ComponentModel;

namespace MDM.BVCR.Utility.Enums.Lifecycles
{
    /// <summary>
    /// Tiến độ sửa chữa
    /// </summary>
    public enum RepairProgress
    {
        [Description("Đang sửa chữa")]
        Progress1,
        [Description("Hoàn thành")]
        Progress2,
        [Description("Chờ đơn vị bên ngoài")]
        Progress3,
        [Description("Dự trù vật tư")]
        Progress4,
        [Description("Lập hồ sơ mua sắm")]
        Progress5
    }
}
