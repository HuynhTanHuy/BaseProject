using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MDM.BVCR.Utility.Enums.Lifecycles
{
    public enum RepairButton
    {
        [Description("Xem")]
        Button1,

        [Description("Sửa yêu cầu")]
        Button2,

        [Description("Xác nhận")]
        Button3,

        [Description("Tiếp nhận")]
        Button4,

        [Description("Phân công")]
        Button5,

        [Description("Nhận khảo sát")]
        Button6,

        [Description("Đánh giá")]
        Button7,

        [Description("Duyệt đánh giá")]
        Button8,

        [Description("Chuyển ra")]
        Button9,

        [Description("Dự trù vật tư")]
        Button10,

        [Description("Sửa chữa")]
        Button11,

        [Description("Chuyển vào")]
        Button12,

        [Description("Duyệt dự trù")]
        Button13,

        [Description("Lập xong HSMS")]
        Button14,

        [Description("Hoàn thành")]
        Button15,

        [Description("Hẹn khảo sát")]
        Button16,
    }
}
