using System.ComponentModel;

namespace MDM.BVCR.Utility.Enums.Lifecycles
{
    /// <summary>
    /// Tiến độ thực hiện
    /// </summary>
    public enum ImplementationProgress
    {
        [Description("Đang thực hiện")]
        Processing,
        [Description("Hoàn thành")]
        Complete,
        [Description("Phát sinh sửa chữa")]
        AriseRepair,
        [Description("Đang sửa chữa")]
        Repairing
    }
}
