namespace MDM.BVCR.Domain.ViewModels.Payments.Invoices
{
    public class InvoiceDetailViewModel : ViewModelEntityNotDelete
    {
        /// <summary>
        /// Id hóa đơn
        /// </summary>
        public Guid InvoiceId { get; set; }

        /// <summary>
        /// Id hạng mục hợp đồng
        /// </summary>
        public Guid ContractDetailId { get; set; }

        /// <summary>
        /// Tên hàng hóa dịch vụ
        /// </summary>
        public string? Name { get; set; }

        /// <summary>
        /// Số lô
        /// </summary>
        public string? LotNo { get; set; }

        /// <summary>
        /// Ngày hết hạn
        /// </summary>
        public DateTime? ExpireDate { get; set; }

        /// <summary>
        /// Đơn vị tính
        /// </summary>
        public string Unit { get; set; }

        /// <summary>
        /// Số lượng
        /// </summary>
        public decimal Quantity { get; set; }

        /// <summary>
        /// Đơn giá
        /// </summary>
        public decimal UnitPrice { get; set; }

        /// <summary>
        /// Thành tiền
        /// </summary>
        public decimal Amount { get; set; }

        /// <summary>
        /// Ghi chú
        /// </summary>
        public string? Note { get; set; }
    }
}
