namespace MDM.BVCR.Domain.PostViewModels.Payments.AdvancePayments
{
    public class PostAdvancePaymentRequestViewModel
    {
        /// <summary>
        /// Ngày lập đề nghị
        /// </summary>
        public DateTime RequestDate { get; set; }

        /// <summary>
        /// Số đề nghị
        /// </summary>
        public string No { get; set; }

        /// <summary>
        /// Tỷ lệ tạm ứng (%)
        /// </summary>
        public decimal AdvanceRate { get; set; }

        /// <summary>
        /// Số tiền tạm ứng
        /// </summary>
        public decimal AdvanceAmount { get; set; }

        /// <summary>
        /// Hạn thanh toán
        /// </summary>
        public DateTime DueDate { get; set; }

        /// <summary>
        /// Ghi chú
        /// </summary>
        public string? Note { get; set; }

        /// <summary>
        /// Id người đề nghị
        /// </summary>
        public Guid RequesterId { get; set; }

        /// <summary>
        /// Ngày ký
        /// </summary>
        public DateTime? SignDate { get; set; }

        /// <summary>
        /// Trạng thái ký
        /// </summary>
        public bool IsSign { get; set; }

        /// <summary>
        /// Id hợp đồng (nullable)
        /// </summary>
        public Guid? ContractId { get; set; }

        /// <summary>
        /// Id tài khoản ngân hàng nhà cung cấp
        /// </summary>
        public Guid? SupplierBankAccountId { get; set; }
    }
}
