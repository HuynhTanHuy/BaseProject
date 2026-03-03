using MDM.BVCR.Core.Models.Hospitals;
using MDM.BVCR.Core.Models.Storages;
using MDM.BVCR.Core.Models.Suppliers;
using MDM.BVCR.Utility.Enums.Equipments;
using System.ComponentModel.DataAnnotations.Schema;

namespace MDM.BVCR.Core.Models.Equipments;

/// <summary>
/// Vật tư tiêu hao
/// </summary>
public class ConsumableMaterial : AuditedEntityUser
{
    /// <summary>
    /// Id thiết bị
    /// </summary>
    public Guid? EquipmentId { get; set; }

    /// <summary>
    /// Thiết bị
    /// </summary>
    public virtual Equipment Equipment { get; set; }

    /// <summary>
    /// Id nhà cung cấp
    /// </summary>
    public Guid SupplierId { get; set; }

    /// <summary>
    /// Nhà cung cấp
    /// </summary>
    public virtual Supplier Supplier { get; set; }
    
    /// <summary>
    /// Khoa phòng yêu cầu - Số chứng từ
    /// </summary>
    public string DocumentNumber { get; set; }
    
    /// <summary>
    /// Khoa phòng yêu cầu - Mã khoa
    /// </summary>
    public string DepartmentCode { get; set; }
    
    /// <summary>
    /// Khoa phòng yêu cầu - Mã yêu cầu
    /// </summary>
    public string RequestCode { get; set; }
    
    /// <summary>
    /// Khoa phòng yêu cầu - Tên yêu cầu
    /// </summary>
    public string RequestName { get; set; }
    
    /// <summary>
    /// Khoa phòng yêu cầu - Số hóa đơn
    /// </summary>
    public string InvoiceNumber { get; set; }
    
    /// <summary>
    /// Mã trên phần mềm quản lí tài sản
    /// </summary>
    public string CodeTSCD { get; set; }

    /// <summary>
    /// Mã
    /// </summary>
    public string Code { get; set; }

    /// <summary>
    /// Tên
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// Đơn vị tính
    /// </summary>
    public string UnitOfMeasurement { get; set; }

    /// <summary>
    /// Nhãn hiệu
    /// </summary>
    public string Brand { get; set; }

    /// <summary>
    /// Số seri
    /// </summary>
    public string Serial { get; set; }

    /// <summary>
    /// Ngày nhập
    /// </summary>
    public DateTime? ImportDate { get; set; }
    
    /// <summary>
    /// Đơn giá
    /// </summary>
    [Column(TypeName = "decimal(11,0)")]
    public decimal UnitPrice { get; set; }
    
    /// <summary>
    /// Số lượng
    /// </summary>
    public int Quantity { get; set; }
    
    /// <summary>
    /// Thành tiền
    /// </summary>
    [Column(TypeName = "decimal(11,0)")]
    public decimal TotalAmount { get; set; }
    
    /// <summary>
    /// VAT
    /// </summary>
    [Column(TypeName = "decimal(9,0)")]
    public decimal VATRate { get; set; }

    /// <summary>
    /// Tiền thuế
    /// </summary>
    [Column(TypeName = "decimal(11,0)")]
    public decimal TaxAmount { get; set; }
    
    /// <summary>
    /// Tiền hàng
    /// </summary>
    [Column(TypeName = "decimal(11,0)")]
    public decimal GoodsAmount { get; set; }

    /// <summary>
    /// Tiền hàng
    /// </summary>
    [Column(TypeName = "decimal(11,0)")]
    public decimal InstallationFee { get; set; }

    /// <summary>
    /// Tổng cộng
    /// </summary>
    [Column(TypeName = "decimal(11,0)")]
    public decimal Total { get; set; }
    
    /// <summary>
    /// Nước sản xuất
    /// </summary>
    public string CountryOfManufacture { get; set; }
    
    /// <summary>
    /// Hãng sản xuất
    /// </summary>
    public string Manufacturer { get; set; }
    
    /// <summary>
    /// Năm sản xuất
    /// </summary>
    public string YearOfManufacture { get; set; }

    /// <summary>
    /// Xuất xứ
    /// </summary>
    public string Origin { get; set; }
    
    /// <summary>
    /// Mã lô
    /// </summary>
    public string BatchCode { get; set; }
    
    /// <summary>
    /// Tỉ lệ
    /// </summary>
    public int Rate { get; set; }
    
    /// <summary>
    /// Lô - Số lượng
    /// </summary>
    public int BatchQuantity { get; set; }
    
    /// <summary>
    /// Lô - Đơn giá
    /// </summary>
    [Column(TypeName = "decimal(11,0)")]
    public decimal BatchUnitPrice { get; set; }
    
    /// <summary>
    /// Lô - Nhập
    /// </summary>
    public bool IsImport { get; set; }
    
    /// <summary>
    /// Lô - Quy cách
    /// </summary>
    public string Specification { get; set; }
    
    /// <summary>
    /// Lô - Ghi chú
    /// </summary>
    public string Note { get; set; }
    
    /// <summary>
    /// Số lượng chờ xử lý
    /// </summary>
    public int PendingQuantity { get; set; }

    /// <summary>
    /// Đi kèm thiết bị
    /// </summary>
    public bool IsIncludedWithEquipment { get; set; }

    /// <summary>
    /// Loại vật tư tiêu hao
    /// </summary>
    public ConsumableMaterialType Type { get; set; }

    /// <summary>
    /// Id Nhóm vật tư tiêu hao
    /// </summary>
    public Guid ConsumableMaterialGroupId { get; set; }

    /// <summary>
    /// Nhóm vật tư tiêu hao
    /// </summary>
    public virtual ConsumableMaterialGroup ConsumableMaterialGroup { get; set; }

    /// <summary>
    /// Id nhân viên quản lí
    /// </summary>
    public Guid ManagementId { get; set; }

    /// <summary>
    /// Nhân viên quản lí
    /// </summary>
    public virtual Staff Management { get; set; }

    /// <summary>
    /// Id kho
    /// </summary>
    public Guid StorageId { get; set; }

    /// <summary>
    /// Kho
    /// </summary>
    public virtual Storage Storage { get; set; }

    /// <summary>
    /// Id tổ quản lý
    /// </summary>
    public Guid GroupId { get; set; }

    /// <summary>
    /// Tổ quản lý
    /// </summary>
    public virtual Group Group { get; set; }

   
}