namespace MDM.BVCR.Domain.ViewModels.Payments
{
    public class PaymentRequestViewModel : ViewModelEntityNotDelete
    {
        /// <summary>
        /// Số đề nghị thanh toán
        /// </summary>
        public string No { get; set; }

        /// <summary>
        /// Ngày lập đề nghị
        /// </summary>
        public DateTime? RequestDate { get; set; }
        public DateTime? ExpectedPaymentDeadline { get; set; }

        /// <summary>
        /// Nội dung đề nghị
        /// </summary>
        public string Content { get; set; }

        /// <summary>
        /// Thời gian từ
        /// </summary>
        public DateTime? FromDate { get; set; }

        /// <summary>
        /// Thời gian đến
        /// </summary>
        public DateTime? ToDate { get; set; }

        /// <summary>
        /// Tổng số tiền
        /// </summary>
        public decimal TotalAmount { get; set; }

        /// <summary>
        /// Số tiền tạm ứng đã trừ
        /// </summary>
        public decimal AdvanceDeductedAmount { get; set; }

        /// <summary>
        /// Số tiền thực thanh toán
        /// </summary>
        public decimal ActualPaymentAmount { get; set; }

        /// <summary>
        /// Ghi chú
        /// </summary>
        public string Note { get; set; }

        /// <summary>
        /// Ngày ký
        /// </summary>
        public DateTime? SignDate { get; set; }

        /// <summary>
        /// Trạng thái ký
        /// </summary>
        public bool IsSign { get; set; }

        /// <summary>
        /// Id hợp đồng
        /// </summary>
        public Guid ContractId { get; set; }
        public string ContractNo { get; set; }

        /// <summary>
        /// Id người đề nghị
        /// </summary>
        public Guid? RequesterId { get; set; }
       

        /// <summary>
        /// Tên người đề nghị
        /// </summary>
        public string RequesterName { get; set; }

        /// <summary>
        /// Id phương thức thanh toán
        /// </summary>
        public Guid? PaymentMethodId { get; set; }

        /// <summary>
        /// Tên phương thức thanh toán
        /// </summary>
        public string PaymentMethodName { get; set; }

        /// <summary>
        /// Id phòng ban
        /// </summary>
        public Guid? DepartmentId { get; set; }
        public string DepartmentName { get; set; }

        /// <summary>
        /// Tên tài khoản
        /// </summary>
        public string AccountHolderName { get; set; }

        /// <summary>
        /// Id tài khoản ngân hàng nhà cung cấp
        /// </summary>
        public Guid? SupplierBankAccountId { get; set; }
        public string SupplierBankAccountNumber { get; set; }
        public string SupplierBankAccountHolderName { get; set; }
        public string SupplierBankAccountBranchName { get; set; }
        public Guid? SupplierBankAccountBankId { get; set; }
        public string SupplierBankAccountBankCode { get; set; }
        public string SupplierBankAccountBankName { get; set; }
    }
}
