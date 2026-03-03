using System.ComponentModel;

namespace MDM.BVCR.Utility.Enums.Storages
{
    /// <summary>
    /// Trạng thái phiếu nhập kho
    /// </summary>
    public enum GoodsReceivedNoteStatus
    {
        [Description("Chờ duyệt")]
        Pending,
        [Description("Đã duyệt")]
        Approved,
        [Description("Không duyệt")]
        NotApproved,
        [Description("Đã nhập kho")]
        Storaged
    }
}
