using MDM.BVCR.Domain.ViewModels.Equipments;
using MDM.BVCR.Domain.ViewModels.Storages;
using MDM.BVCR.Utility.Enums.Lifecycles;
using Newtonsoft.Json;

namespace MDM.BVCR.Domain.ViewModels.Lifecycles;

public class LifecycleViewModel : ViewModelEntityUser
{
    /// <summary>
    /// Loại lượt (Bảo hành || Bảo trì || Kiểm định || Sửa chữa)
    /// </summary>
    [JsonProperty(nameof(Type))]
    public LifecycleType Type { get; set; }

    /// <summary>
    /// Đơn vị thực hiện
    /// </summary>
    [JsonProperty(nameof(UnitName))]
    public string UnitName { get; set; }
    
    /// <summary>
    /// Kỹ sư giám sát/thực hiện
    /// </summary>
    [JsonProperty(nameof(SupervisingEngineerName))]
    public string SupervisingEngineerName { get; set; }
    
    /// <summary>
    /// Nhân viên khoa xác nhận
    /// </summary>
    [JsonProperty(nameof(DepartmentStaffName))]
    public string DepartmentStaffName { get; set; }
    
    /// <summary>
    /// Ngày bắt đầu thực hiện
    /// </summary>
    [JsonProperty(nameof(StartDate))]
    public DateTime StartDate { get; set; }

    /// <summary>
    /// Ngày hoàn thành
    /// </summary>
    [JsonProperty(nameof(CompleteDate))]
    public DateTime? CompleteDate { get; set; }
}
public class AllInfoViewModel
{
    /// <summary>
    /// Lịch sử quản lý thiết bị
    /// </summary>
    public List<EquipmentManagementViewModel> Managements { get; set; }
    /// <summary>
    /// Đơn vị bảo hành
    /// </summary>
    public List<WarrantyUnitViewModel> WarrantyUnits { get; set; }

    /// <summary>
    /// Đơn vị bảo trì
    /// </summary>
    public List<MaintenanceUnitViewModel> MaintenanceUnits { get; set; }

    /// <summary>
    /// Đơn vị kiểm định
    /// </summary>
    public List<InspectionUnitViewModel> InspectionUnits { get; set; }

    /// <summary>
    /// Đơn vị sửa chữa
    /// </summary>
    public List<RepairUnitViewModel> RepairUnits { get; set; }

    /// <summary>
    /// Đơn vị cho mượn
    /// </summary>
    public List<LendingUnitViewModel> LendingUnits { get; set; }

    /// <summary>
    /// Lượt bảo hành
    /// </summary>
    public List<WarrantyHitViewModel> WarrantyHits { get; set; }

    /// <summary>
    /// Lượt bảo trì
    /// </summary>
    public List<MaintenanceHitViewModel> MaintenanceHits { get; set; }

    /// <summary>
    /// Lượt kiểm định
    /// </summary>
    public List<InspectionHitViewModel> InspectionHits { get; set; }
    /// <summary>
    /// Lượt sửa chữa
    /// </summary>
    public List<RepairHitViewModel> RepairHits { get; set; }
    /// <summary>
    /// Yêu cầu sửa chữa
    /// </summary>
    public List<RepairRequestViewModel> RepairRequests { get; set; }
    public PurchaseProposalFormViewModel PurchaseProposalForm { get; set; }
    public List<GoodsReceivedNoteViewModel> GoodsReceivedNotes { get; set; }
    public List<GoodsDeliveryNoteViewModel> GoodsDeliveryNotes { get; set; }
}