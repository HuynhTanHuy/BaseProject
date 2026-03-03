using System.ComponentModel;

namespace MDM.BVCR.Utility.Enums.Storages
{
    /// <summary>
    /// Trạng thái phiếu xuất kho
    /// ")]
    public enum GoodsDeliveryNoteStatus
    {
        [Description("Chờ duyệt")]
        Pending,
        [Description("Đã duyệt")]
        Approved,
        [Description("Không duyệt")]
        NotApproved,
        [Description("Đã xuất kho")]
        Released
    }
}
