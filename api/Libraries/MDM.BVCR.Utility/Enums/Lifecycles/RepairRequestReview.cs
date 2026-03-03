using System.ComponentModel;

namespace MDM.BVCR.Utility.Enums.Lifecycles
{
    /// <summary>
    /// Đáng giá phiếu yêu cầu sửa chữa
    /// </summary>
    public enum RepairRequestReview
    {
        [Description("Có thể sửa ngay")]
        Review1,
        [Description("Cần vật tư thay thế")]
        Review2,
        [Description("Cần đơn vị bên ngoài đánh giá")]
        Review3,
        [Description("Chuyển đánh giá bên ngoài")]
        Review4,
        [Description("Chuyển sửa chữa bên ngoài")]
        Review5
    }
}
