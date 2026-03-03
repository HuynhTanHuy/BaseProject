using System.ComponentModel;

namespace MDM.BVCR.Utility.Enums.Lifecycles
{
    /// <summary>
    /// Trạng thái phiếu yêu cầu sửa chữa
    /// </summary>
    public enum RepairRequestStatus
    {
        [Description("Đã gửi yêu cầu")]
        Status1,

        [Description("Phòng TTBYT đã nhận yêu cầu")]
        Status2,

        [Description("Đã phân công kỹ sư khảo sát")]
        Status3,

        [Description("Đã khảo sát")]
        Status4,

        [Description("Chờ đơn vị bên ngoài đánh giá")]
        Status5,

        [Description("Đang dự trù vật tư")]
        Status6,

        [Description("Đang lập hồ sơ mua sắm")]
        Status7,

        [Description("Đang chờ lãnh đạo phê duyệt hồ sơ mua sắm")]
        Status8,

        [Description("Đang sửa chữa")]
        Status9,

        [Description("Hoàn thành")]
        Status10,

        [Description("Đang chuyển đánh giá bên ngoài")]
        Status11,

        [Description("Đang chuyển sửa chữa bên ngoài")]
        Status12,

        [Description("Đã duyệt đánh giá")]
        Status13,

        [Description("Yêu cầu đánh giá lại")]
        Status14,

        [Description("Thu hồi thiết bị về kho chờ sửa chữa")]
        Status15,

        [Description("Thu hồi thiết bị về kho thanh lý")]
        Status16
    }
}
