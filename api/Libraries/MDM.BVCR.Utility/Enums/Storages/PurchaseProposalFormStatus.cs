using System.ComponentModel;

namespace MDM.BVCR.Utility.Enums.Storages
{
    /// <summary>
    /// Trạng thái phiếu đề nghị mua sắm
    /// </summary>
    public enum PurchaseProposalFormStatus
    {
         [Description("Đã gửi đề nghị")]
        Status1,
         [Description("Phòng TTBYT đã duyệt đề nghị")]
        Status2,
         [Description("Phòng TTBYT không duyệt đề nghị")]
        Status3,
         [Description("Lãnh đạo bệnh viện đã duyệt đề nghị")]
        Status4,
         [Description("Lãnh đạo bệnh viện không duyệt đề nghị")]
        Status5,
         [Description("Đang làm hồ sơ yêu cầu kỹ thuật")]
        Status6,
         [Description("Tổ trưởng kỹ thuật đã duyệt hồ sơ")]
        Status7,
         [Description("Tổ trưởng kỹ thuật không duyệt hồ sơ")]
        Status8,
         [Description("Lãnh đạo phòng TTBYT đã duyệt hồ sơ")]
        Status9,
         [Description("Lãnh đạo phòng TTBYT không duyệt hồ sơ")]
        Status10,
         [Description("Lãnh đạo bệnh viện đã duyệt hồ sơ")]
        Status11,
         [Description("Lãnh đạo bệnh viện không duyệt hồ sơ")]
        Status12,
         [Description("Thông báo chào giá")]
        Status13,
         [Description("Kết quả chào giá")]
        Status14,
         [Description("Trình giá kế hoạch")]
        Status15,
         [Description("Hợp đồng thầu")]
        Status16
    }

}