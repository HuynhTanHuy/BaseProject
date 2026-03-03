using System.ComponentModel;

namespace MDM.BVCR.Utility.Enums.Storages
{
    /// <summary>
    /// Trạng thái thanh lý
    /// </summary>
    public enum LiquidationStatus
    {
        [Description("Đang lập danh sách")]
        Status1,
        [Description("Chờ lãnh đạo phòng phê duyệt")]
        Status2,
        [Description("Lãnh đạo phòng đã phê duyệt")]
        Status3,
        [Description("Lãnh đạo phòng không phê duyệt")]
        Status4,
        [Description("Lãnh đạo bệnh viện đã phê duyệt")]
        Status5,
        [Description("Đã gửi Bộ")]
        Status6,
        [Description("Bộ quyết định thanh lý")]
        Status7,
        [Description("Thành lập hội đồng")]
        Status8,
        [Description("Thẩm định giá - Chào giá - Đấu giá")]
        Status9,
        [Description("Làm hợp đồng")]
        Status10,
        [Description("Bàn giao - Thanh lý hợp đồng")]
        Status11,
        [Description("Hoàn thành")]
        Status12
    }
}
