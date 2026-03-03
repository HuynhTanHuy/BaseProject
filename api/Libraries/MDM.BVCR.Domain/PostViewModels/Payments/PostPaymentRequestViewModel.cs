namespace MDM.BVCR.Domain.PostViewModels.Payments
{
    public class PostPaymentRequestViewModel:ViewModelEntity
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

        /// <summary>
        /// Id người đề nghị
        /// </summary>
        public Guid? RequesterId { get; set; }

        /// <summary>
        /// Id phương thức thanh toán
        /// </summary>
        public Guid? PaymentMethodId { get; set; }

        /// <summary>
        /// Id phòng ban
        /// </summary>
        public Guid? DepartmentId { get; set; }

        /// <summary>
        /// Id tài khoản ngân hàng nhà cung cấp
        /// </summary>
        public Guid? SupplierBankAccountId { get; set; }
    }
}
