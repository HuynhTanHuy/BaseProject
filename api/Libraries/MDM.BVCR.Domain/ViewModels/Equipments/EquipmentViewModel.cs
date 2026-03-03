using MDM.BVCR.Domain.ViewModels.Files;
using MDM.BVCR.Domain.ViewModels.Storages;
using MDM.BVCR.Utility.Enums.Equipments;

namespace MDM.BVCR.Domain.ViewModels.Equipments;

public class EquipmentViewModel : ViewModelEntityUser
{
    /// <summary>
    /// Id thiết bị cha
    /// </summary>
    public Guid? ParentId { get; set; }


    /// <summary>
    /// Mã trên GMDN
    /// </summary>
    public Guid? EquipmentGMDNId { get; set; }
    public string EquipmentGMDNCode { get; set; }
    public string EquipmentGMDNName { get; set; }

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
    public string Code { get; set; }

    /// <summary>
    /// Tên
    /// </summary>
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
    public DateTime ManufacturingDate { get; set; }

    /// <summary>
    /// Ngày xuất xưởng
    /// </summary>
    public DateTime? FactoryExitDate { get; set; }

    /// <summary>
    /// Ngày hết hạn
    /// </summary>
    public DateTime ExpiryDate { get; set; }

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
    public string EquipmentGroupName { get; set; }

    /// <summary>
    /// Id loại thiết bị
    /// </summary>
    public Guid? EquipmentTypeId { get; set; }

    /// <summary>
    /// Loại thiết bị
    /// </summary>
    public string EquipmentTypeName { get; set; }

    /// <summary>
    /// Trạng thái thiết bị
    /// </summary>
    public EquipmentStatus Status { get; set; }

    /// <summary>
    /// Tình trạng thiết bị
    /// </summary>
    public EquipmentCondition Condition { get; set; }

    /// <summary>
    /// Id phương thức hình thành
    /// </summary>
    public Guid? FormingMethodId { get; set; }

    /// <summary>
    /// Phương thức hình thành
    /// </summary>
    public string FormingMethodName { get; set; }

    /// <summary>
    /// Id hình thức bố trí sử dụng
    /// </summary>
    public Guid? UsageLayoutId { get; set; }

    /// <summary>
    /// Hình thức bố trí sử dụng
    /// </summary>
    public string UsageLayoutName { get; set; }

    /// <summary>
    /// Id nguồn kinh phí
    /// </summary>
    public Guid? FundingSourceId { get; set; }

    /// <summary>
    /// Nguồn kinh phí
    /// </summary>
    public string FundingSourceName { get; set; }

    /// <summary>
    /// Id nhà cung cấp
    /// </summary>
    public Guid? SupplierId { get; set; }

    /// <summary>
    /// Nhà cung cấp
    /// </summary>
    public string SupplierName { get; set; }

    /// <summary>
    /// Đường dẫn ảnh đại diện
    /// </summary>
    public string MainImagePath { get; set; }

    /// <summary>
    /// Đơn giá trước thuế GTGT
    /// </summary>
    public decimal PriceBeforeVAT { get; set; }

    /// <summary>
    /// Tỉ lệ thuế GTGT
    /// </summary>
    public decimal VATRate { get; set; }

    /// <summary>
    /// Tiền thuế VAT
    /// </summary>
    public decimal VATAmount { get; set; }

    /// <summary>
    /// Thuế GTGT nguyên gốc
    /// </summary>
    public bool IsOriginalVAT { get; set; }

    /// <summary>
    /// Đơn giá sau thuế GTGT
    /// </summary>
    public decimal PriceAfterVAT { get; set; }

    /// <summary>
    /// Chi phí khác
    /// </summary>
    public decimal OtherCosts { get; set; }

    /// <summary>
    /// Nguyên giá
    /// </summary>
    public decimal OriginalPrice { get; set; }

    /// <summary>
    /// Nguồn ngân sách khác
    /// </summary>
    public string OtherFundingSource { get; set; }

    /// <summary>
    /// Số tiền từ nguồn ngân sách khác
    /// </summary>
    public decimal OtherFundingSourceAmount { get; set; }

    /// <summary>
    /// Hao mòn lũy kế
    /// </summary>
    public decimal AccumulatedDepreciation { get; set; }

    /// <summary>
    /// Giá trị còn lại
    /// </summary>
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
    public decimal DepreciationRate { get; set; }

    /// <summary>
    /// Giá trị khấu hao/lần
    /// </summary>
    public decimal DepreciationAmountPerTime { get; set; }

    /// <summary>
    /// Số lần đã khấu hao
    /// </summary>
    public int DepreciatedTimes { get; set; }

    /// <summary>
    /// Đang xử lý
    /// </summary>
    public bool IsPending { get; set; }

    /// <summary>
    /// Quản lí thiết bị
    /// </summary>
    public EquipmentManagementViewModel Management { get; set; }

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
    /// Cảnh báo mức độ thấp (ngày)
    /// </summary>
    public int LowLevelWarningOnDate { get; set; }

    /// <summary>
    /// Số quyết định
    /// </summary>
    public string DecisionNumber { get; set; }

    /// <summary>
    /// Số hợp đồng
    /// </summary>
    public string ContractNumber { get; set; }
    /// <summary>
    /// Ngày quyết định
    /// </summary>
    public DateTime? DecisionDate { get; set; }
    /// <summary>
    /// Ngày hợp đồng
    /// </summary>
    public DateTime? ContractDate { get; set; }

    /// <summary>
    /// Số hóa đơn
    /// </summary>
    public string InvoiceNumber { get; set; }
    /// <summary>
    /// Ngày hóa đơn
    /// </summary>
    public DateTime? InvoiceDate { get; set; }
    public Guid? BiddingPackageId { get; set; }
    public Guid? BiddingPackageItemId { get; set; }
}

public class EquipmentFilesViewModel
{
    /// <summary>
    /// Danh sách tài liệu pháp lý
    /// </summary>
    public List<UploadFileInfoViewModel> LegalDocuments { get; set; }

    /// <summary>
    /// Danh sách tài liệu kỹ thuật
    /// </summary>
    public List<UploadFileInfoViewModel> TechnicalDocuments { get; set; }

    /// <summary>
    /// Danh sách hình ảnh
    /// </summary>
    public List<UploadFileInfoViewModel> Images { get; set; }
    /// <summary>
    /// Danh sách tài liệu thanh lý
    /// </summary>
    public List<UploadFileInfoViewModel> LiquidationFiles { get; set; }

    /// <summary>
    /// Danh sách Biểu hiện lỗi
    /// </summary>
    public List<UploadFileInfoViewModel> ErrorExpressionImages { get; set; }
    /// <summary>
    /// Danh sách tài liệu khác
    /// </summary>
    public List<UploadFileInfoViewModel> OtherFiles { get; set; }

}

public class EquipmentQRViewModel
{
    public string Code { get; set; }
    public byte[] BitMap { get; set; }
}