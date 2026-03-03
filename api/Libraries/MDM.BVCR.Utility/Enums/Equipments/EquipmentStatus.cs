using System.ComponentModel;
using System.Reflection;

namespace MDM.BVCR.Utility.Enums.Equipments;

/// <summary>
/// Trạng thái thiết bị
/// </summary>
public enum EquipmentStatus
{
    [Description("Đang sử dụng")]
    Status1,
    [Description("Tái sử dụng")]
    Status2,
    [Description("Lưu kho")]
    Status3,
    [Description("Chờ thanh lý")]
    Status4,
    [Description("Đang thanh lý")]
    Status5,
    [Description("Đã thanh lý")]
    Status6,
    [Description("Hoàn trả")]
    Status7,
    [Description("Đang bảo trì")]
    Status8,
    [Description("Đang kiểm định")]
    Status9,
    [Description("Đang sửa chữa")]
    Status10,
    [Description("Yêu cầu sửa chữa")]
    Status11,
    [Description("Không xác định")]
    Status12
}
public static class EnumExtensions
{
    public static string GetDescription(this Enum value)
    {
        if (value == null) return string.Empty;

        var field = value.GetType().GetField(value.ToString());
        var attribute = field?.GetCustomAttribute<DescriptionAttribute>();
        return attribute?.Description ?? value.ToString();
    }
}