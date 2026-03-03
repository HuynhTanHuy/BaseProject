using MDM.BVCR.Core.Models.BiddingPackages;
using MDM.BVCR.Core.Models.Contract;
using MDM.BVCR.Domain.ViewModels.Storages;

namespace MDM.BVCR.Domain.ViewModels.Contracts
{
    public class ContractViewModel : ViewModelEntityNotDelete
    {
        /// <summary>
        /// Số hợp đồng
        /// </summary>
        public string No { get; set; }
        public string PartnerDisplayName { get; set; }
        
        /// <summary>
        /// Tổng giá trị hợp đồng
        /// </summary>
        public decimal TotalAmount { get; set; }
        /// <summary>
        /// Số tiền tạm ứng
        /// </summary>
        public decimal AdvanceAmount { get; set; }

        /// <summary>
        /// Ngày ký hợp đồng
        /// </summary>
        public DateTime? SignedDate { get; set; }

        /// <summary>
        /// Ngày hiệu lực từ
        /// </summary>
        public DateTime? EffectiveFrom { get; set; }

        /// <summary>
        /// Ngày hiệu lực đến
        /// </summary>
        public DateTime? EffectiveTo { get; set; }

        /// <summary>
        /// Số ngày thanh toán
        /// </summary>
        public int PaymentTermDays { get; set; }
        /// <summary>
        /// Id Người đại diện (bv)
        /// </summary>
        public Guid? RepId { get; set; }
        public string RepName { get; set; }
        public string RepDepartmentName { get; set; }

        /// <summary>
        /// Id phương thức thanh toán
        /// </summary>
        public Guid? PaymentMethodId { get; set; }
        public string PaymentMethodCode { get; set; }
        public string PaymentMethodName { get; set; }

        /// <summary>
        /// Loại đối tác
        /// </summary>
        public Guid? PartnerTypeId { get; set; }
        public string PartnerTypeCode { get; set; }
        public string PartnerTypeName { get; set; }

        /// <summary>
        /// Id loại hợp đồng
        /// </summary>
        public Guid? TypeId { get; set; }
        public string TypeCode { get; set; }
        public string TypeName { get; set; }

        /// <summary>
        /// Trạng thái
        /// </summary>
        public Guid? StatusId { get; set; }
        public string StatusCode { get; set; }
        public string StatusName { get; set; }

        public Guid? SupplierBankAccountId { get; set; }
        public string SupplierBankAccountNumber { get; set; }
        public string SupplierBankAccountHolderName { get; set; }
        public string SupplierBankAccountBranchName { get; set; }
        public Guid? SupplierBankAccountBankId { get; set; }
        public string SupplierBankAccountBankCode { get; set; }
        public string SupplierBankAccountBankName { get; set; }

        public Guid? BiddingPackageId { get; set; }
        public string BiddingPackageNumber { get; set; }
    }
}
