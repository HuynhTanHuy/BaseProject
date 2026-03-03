using System.ComponentModel;

namespace MDM.BVCR.Utility.Enums.Lifecycles
{
    public enum RepairPlanningStatus
    {
        [Description("Chưa duyệt")]
        NotYetApproved,
        [Description("Đã duyệt")]
        Approved,
        [Description("Không duyệt")]
        NotApproved
    }
}
