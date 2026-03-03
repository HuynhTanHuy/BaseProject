using System.ComponentModel;

namespace MDM.BVCR.Utility.Enums.Lifecycles;

public enum LifecycleType
{
    [Description("Bảo hành")]
    Warranty,
    [Description("Bảo trì")]
    Maintenance, 
    [Description("Kiểm định")]
    Inspection,
    [Description("Sửa chữa")]
    Repair 
}