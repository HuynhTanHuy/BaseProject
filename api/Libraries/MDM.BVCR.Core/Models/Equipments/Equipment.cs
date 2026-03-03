using MDM.BVCR.Core.Models.BiddingPackages;
using MDM.BVCR.Core.Models.Files;
using MDM.BVCR.Core.Models.Lifecycles;
using MDM.BVCR.Core.Models.Storages;
using MDM.BVCR.Core.Models.Suppliers;
using MDM.BVCR.Utility.Enums.Equipments;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MDM.BVCR.Core.Models.Equipments
{
    /// <summary>
    /// Thiết bị
    /// </summary>
    public class Equipment : AuditedEntityUser
    {
        
        /// <summary>
        /// Id thiết bị cha
        /// </summary>
        public Guid? ParentId { get; set; }

        /// <summary>
        /// Thiết bị cha
        /// </summary>
        public virtual Equipment Parent { get; set; }

        /// <summary>
        /// Mã trên phần mềm quản lí tài sản
        /// </summary>
        public string CodeTSCD { get; set; }
        /// <summary>
        /// Mã BHYT
        /// </summary>
        public string CodeBHYT { get; set; }

        /// <summary>
        /// Mã quản lí
        /// </summary>
        [Required]
        public string Code { get; set; }

        /// <summary>
        /// Tên
        /// </summary>
        [Required]
        public string Name { get; set; }

        /// <summary>
        /// Tên khác
        /// </summary>
        public string AnotherName { get; set; }

        /// <summary>
        /// Tên viết tắt
        /// </summary>
        public string Abbreviation { get; set; }

        /// <summary>
        /// Nhãn hiệu
        /// </summary>
        public string Brand { get; set; }

        /// <summary>
        /// Số seri
        /// </summary>
        public string Serial { get; set; }

        /// <summary>
        /// Hãng sản xuất
        /// </summary>
        public string Manufacturer { get; set; }

        /// <summary>
        /// Xuất xứ
        /// </summary>
        public string Origin { get; set; }

        /// <summary>
        /// Nơi nhập máy
        /// </summary>
        public string PlaceOfImport { get; set; }

        /// <summary>
        /// Số giấy phép đăng ký hoặc lưu hành sản phẩm
        /// </summary>
        public string LicenseNumber { get; set; }

        /// <summary>
        /// Thông số kỹ thuật
        /// </summary>
        public string Specifications { get; set; }

        /// <summary>
        /// Đơn vị tính
        /// </summary>
        public string Unit { get; set; }

        /// <summary>
        /// Ghi chú
        /// </summary>
        public string Note { get; set; }

        /// <summary>
        /// Mô tả
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Thao tác sử dụng
        /// </summary>
        public string UsageOperation { get; set; }

        /// <summary>
        /// Quy cách
        /// </summary>
        public string Regulation { get; set; }

        /// <summary>
        /// Vị trí đặt thiết bị
        /// </summary>
        public string Location { get; set; }

        /// <summary>
        /// Là tài sản đã xác lập quyền sở hữu toàn dân
        /// </summary>
        public bool IsPublic { get; set; }

        /// <summary>
        /// Ngày nhập thiết bị
        /// </summary>
        public DateTime? ImportDate { get; set; }

        /// <summary>
        /// Ngày sản xuất
        /// </summary>
        public DateTime? ManufacturingDate { get; set; }

        /// <summary>
        /// Ngày xuất xưởng
        /// </summary>
        public DateTime? FactoryExitDate { get; set; }

        /// <summary>
        /// Ngày hết hạn
        /// </summary>
        public DateTime? ExpiryDate { get; set; }

        /// <summary>
        /// Ngày đưa vào sử dụng
        /// </summary>
        public DateTime? InServiceDate { get; set; }

        /// <summary>
        /// Id nhóm thiết bị
        /// </summary>
        public Guid? EquipmentGroupId { get; set; }

        /// <summary>
        /// Nhóm thiết bị
        /// </summary>
        public virtual EquipmentGroup EquipmentGroup { get; set; }

        /// <summary>
        /// Id loại thiết bị
        /// </summary>
        public Guid? EquipmentTypeId { get; set; }

        /// <summary>
        /// Loại thiết bị
        /// </summary>
        public virtual EquipmentType EquipmentType { get; set; }

        /// <summary>
        /// Trạng thái thiết bị
        /// </summary>
        public EquipmentStatus Status { get; set; }

        /// <summary>
        /// Tình trạng thiết bị
        /// </summary>
        public EquipmentCondition? Condition { get; set; }

        /// <summary>
        /// Quản lí thiết bị
        /// </summary>
        public virtual ICollection<EquipmentManagement> Managements { get; set; }

        /// <summary>   
        /// Id phương thức hình thành
        /// </summary>
        public Guid? FormingMethodId { get; set; }

        /// <summary>
        /// Phương thức hình thành
        /// </summary>
        public virtual FormingMethod FormingMethod { get; set; }

        /// <summary>
        /// Id hình thức bố trí sử dụng
        /// </summary>
        public Guid? UsageLayoutId { get; set; }

        /// <summary>
        /// Hình thức bố trí sử dụng
        /// </summary>
        public virtual UsageLayout UsageLayout { get; set; }

        /// <summary>
        /// Id nguồn kinh phí
        /// </summary>
        public Guid? FundingSourceId { get; set; }

        /// <summary>
        /// Nguồn kinh phí
        /// </summary>
        public virtual FundingSource FundingSource { get; set; }

        /// <summary>
        /// Id nhà cung cấp
        /// </summary>
        public Guid? SupplierId { get; set; }

        /// <summary>
        /// Nhà cung cấp
        /// </summary>
        public virtual Supplier Supplier { get; set; }

        /// <summary>
        /// Id phiếu đề nghị mua sắm
        /// </summary>
        public Guid? PurchaseProposalFormId { get; set; }

        /// <summary>
        /// Phiếu đề nghị mua sắm
        /// </summary>
        public virtual PurchaseProposalForm PurchaseProposalForm { get; set; }

        /// <summary>
        /// Vật tư không tiêu hao
        /// </summary>
        public virtual ICollection<Material> Materials { get; set; }

        /// <summary>
        /// Vật tư không tiêu hao
        /// </summary>
        public virtual ICollection<ConsumableMaterial> ConsumableMaterials { get; set; }

        /// <summary>
        /// Danh mục kiểm tra của thiết bị
        /// </summary>
        public virtual ICollection<EquipmentChecklist> Checklists { get; set; }

        /// <summary>
        /// Tài liệu thiết bị
        /// </summary>
        public virtual ICollection<EquipmentFile> Files { get; set; }

        /// <summary>
        /// Đơn vị bảo hành
        /// </summary>
        public virtual ICollection<WarrantyUnit> WarrantyUnits { get; set; }

        /// <summary>
        /// Đơn vị bảo trì
        /// </summary>
        public virtual ICollection<MaintenanceUnit> MaintenanceUnits { get; set; }

        /// <summary>
        /// Đơn vị kiểm định
        /// </summary>
        public virtual ICollection<InspectionUnit> InspectionUnits { get; set; }

        /// <summary>
        /// Đơn vị sửa chữa
        /// </summary>
        public virtual ICollection<RepairUnit> RepairUnits { get; set; }

        /// <summary>
        /// Đơn vị cho mượn
        /// </summary>
        public virtual ICollection<LendingUnit> LendingUnits { get; set; }
        
        /// <summary>
        /// Lượt bảo hành
        /// </summary>
        public virtual ICollection<WarrantyHit> WarrantyHits { get; set; }

        /// <summary>
        /// Lượt bảo trì
        /// </summary>
        public virtual ICollection<MaintenanceHit> MaintenanceHits { get; set; }

        /// <summary>
        /// Lượt kiểm định
        /// </summary>
        public virtual ICollection<InspectionHit> InspectionHits { get; set; }

        /// <summary>
        /// Đơn giá trước thuế GTGT
        /// </summary>
        [Column(TypeName = "decimal(11,0)")]
        public decimal PriceBeforeVAT { get; set; }

        /// <summary>
        /// Tỉ lệ thuế GTGT
        /// </summary>
        [Column(TypeName = "decimal(3,1)")]
        public decimal VATRate { get; set; }

        /// <summary>
        /// Tiền thuế VAT
        /// </summary>
        [Column(TypeName = "decimal(9,0)")]
        public decimal VATAmount { get; set; }

        /// <summary>
        /// Thuế GTGT nguyên gốc
        /// </summary>
        public bool IsOriginalVAT { get; set; }

        /// <summary>
        /// Đơn giá sau thuế GTGT
        /// </summary>
        [Column(TypeName = "decimal(11,0)")]
        public decimal PriceAfterVAT { get; set; }

        /// <summary>
        /// Chi phí khác
        /// </summary>
        [Column(TypeName = "decimal(11,0)")]
        public decimal OtherCosts { get; set; }

        /// <summary>
        /// Nguyên giá
        /// </summary>
        [Column(TypeName = "decimal(11,0)")]
        public decimal OriginalPrice { get; set; }

        /// <summary>
        /// Nguồn ngân sách khác
        /// </summary>
        public string OtherFundingSource { get; set; }

        /// <summary>
        /// Số tiền từ nguồn ngân sách khác
        /// </summary>
        [Column(TypeName = "decimal(11,0)")]
        public decimal OtherFundingSourceAmount { get; set; }

        /// <summary>
        /// Hao mòn lũy kế
        /// </summary>
        [Column(TypeName = "decimal(11,0)")]
        public decimal AccumulatedDepreciation { get; set; }

        /// <summary>
        /// Giá trị còn lại
        /// </summary>
        [Column(TypeName = "decimal(11,0)")]
        public decimal RemainingValue { get; set; }

        /// <summary>
        /// Số năm khấu hao
        /// </summary>
        public int DepreciationYears { get; set; }

        /// <summary>
        /// Số lần khấu hao/năm
        /// </summary>
        public int DepreciationTimePerYear { get; set; }

        /// <summary>
        /// Tổng số lần khấu hao
        /// </summary>
        public int TotalDepreciationTimes { get; set; }

        /// <summary>
        /// Tỉ lệ khấu hao
        /// </summary>
        [Column(TypeName = "decimal(4,2)")]
        public decimal DepreciationRate { get; set; }

        /// <summary>
        /// Giá trị khấu hao/lần
        /// </summary>
        [Column(TypeName = "decimal(11,0)")]
        public decimal DepreciationAmountPerTime { get; set; }

        /// <summary>
        /// Số lần đã khấu hao
        /// </summary>
        public int DepreciatedTimes { get; set; }

        /// <summary>
        /// Đang chờ xử lý
        /// </summary>
        public bool IsPending { get; set; }
        
        /// <summary>
        /// Công suất tối đa (tính theo số giờ sử dụng)
        /// </summary>
        public int MaximumCapacityHours { get; set; }

        /// <summary>
        /// Công suất tối đa (tính theo số lần sử dụng)
        /// </summary>
        public int MaximumCapacityTimes { get; set; }

        /// <summary>
        /// Thời gian bảo hành (tháng)
        /// </summary>
        public int WarrantyPeriod { get; set; }

        /// <summary>
        /// Chu kỳ bảo dưỡng (tháng)
        /// </summary>
        public int MaintenanceCycle { get; set; }

        /// <summary>
        /// Chu kỳ kiểm định (tháng)
        /// </summary>
        public int InspectionCycle { get; set; }
        
        /// <summary>
        /// Chu kỳ bảo dưỡng (lượt)
        /// </summary>
        public int MaintenanceCycleOnUsage { get; set; }

        /// <summary>
        /// Cảnh báo mức độ khẩn cấp (lượt)
        /// </summary>
        public int EmergencyLevelWarningOnUsage { get; set; }
        
        /// <summary>
        /// Cảnh báo mức độ trung bình (lượt)
        /// </summary>
        public int MediumLevelWarningOnUsage { get; set; }
        
        /// <summary>
        /// Cảnh báo mức độ thấp (lượt)
        /// </summary>
        public int LowLevelWarningOnUsage { get; set; }
        
        /// <summary>
        /// Cảnh báo mức độ khẩn cấp (ngày)
        /// </summary>
        public int EmergencyLevelWarningOnDate { get; set; }
        
        /// <summary>
        /// Cảnh báo mức độ trung bình (ngày)
        /// </summary>
        public int MediumLevelWarningOnDate { get; set; }
        
        /// <summary>
        /// Cảnh báo mức độ thấp (ngày)s
        /// </summary>
        public int LowLevelWarningOnDate { get; set; }
        /// <summary>
        /// Id GMDN
        /// </summary>
        public Guid? EquipmentGMDNId { get; set; }

        /// <summary>
        /// Thông tin GMDN
        /// </summary>
        public virtual EquipmentGMDN EquipmentGMDN { get; set; }


        public Equipment()
        {
            Managements = [];
            WarrantyUnits = [];
            MaintenanceUnits = [];
            InspectionUnits = [];
            RepairUnits = [];
            WarrantyHits = [];
            MaintenanceHits = [];
            InspectionHits = [];
            Checklists = [];
            Materials = [];
            ConsumableMaterials = [];
        }
    }
}
