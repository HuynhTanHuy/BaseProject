using System.ComponentModel;

namespace MDM.BVCR.Utility.Enums.Lifecycles
{
    /// <summary>
    /// Phương án giải quyết dự trù vật tư sửa chữa
    /// </summary>
    public enum RepairPlannningSolution
    {
        [Description("Yêu cầu dự trù lại")]
        Solution1,
        [Description("Thu hồi thiết bị về kho chờ sửa chữa")]
        Solution2,
        [Description("Thu hồi thiết bị về kho thanh lý")]
        Solution3
    }
}
