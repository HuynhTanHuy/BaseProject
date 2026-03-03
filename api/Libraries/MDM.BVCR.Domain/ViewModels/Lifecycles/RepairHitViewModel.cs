using MDM.BVCR.Utility.Enums.Lifecycles;

namespace MDM.BVCR.Domain.ViewModels.Lifecycles;

public class RepairHitViewModel : ViewModelEntity
{
    public Guid RepairRequestId { get; set; }

    /// <summary>
    /// Id thiết bị
    /// </summary>
    public Guid EquipmentId { get; set; }

    /// <summary>
    /// Thiết bị
    /// </summary>
    public string EquipmentCode { get; set; }
    public string EquipmentName { get; set; }

    /// <summary>
    /// Id Đơn vị thực hiện
    /// </summary>
    public Guid? SupplierId { get; set; }

    /// <summary>
    /// Đơn vị thực hiện
    /// </summary>
    public string UnitName { get; set; }

    /// <summary>
    /// Tiến độ sửa chữa
    /// </summary>
    public string Progress { get; set; }

    /// <summary>
    /// Id Kỹ sư giám sát/ thực hiện
    /// </summary>
    public Guid? SupervisingEngineerId { get; set; }

    /// <summary>
    /// Kỹ sư giám sát/ thực hiện
    /// </summary>
    public string SupervisingEngineerName { get; set; }

    /// <summary>
    /// Id Nhân viên khoa xác nhận
    /// </summary>
    public Guid? DepartmentStaffId { get; set; }

    /// <summary>
    /// Nhân viên khoa xác nhận
    /// </summary>
    public string DepartmentStaffName { get; set; }

    /// <summary>
    /// Ghi chú
    /// </summary>
    public string Note { get; set; }

    /// <summary>
    /// Ngày bắt đầu thực hiện
    /// </summary>
    public DateTime? StartDate { get; set; }

    /// <summary>
    /// Ngày hoàn thành
    /// </summary>
    public DateTime? CompleteDate { get; set; }

    /// <summary>
    /// Ngày kỹ sư xác nhận
    /// </summary>
    public DateTime? EngineerConfirmationDate { get; set; }

    /// <summary>
    /// Ngày khoa xác nhận
    /// </summary>
    public DateTime? DepartmentConfirmationDate { get; set; }
    public string Quality { get; set; }
}
