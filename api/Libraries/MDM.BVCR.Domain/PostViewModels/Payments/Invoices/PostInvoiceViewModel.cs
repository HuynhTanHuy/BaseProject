namespace MDM.BVCR.Domain.PostViewModels.Payments.Invoices
{
    public class PostInvoiceViewModel
    {
        /// <summary>
        /// Id hóa đơn (nullable, dùng cho update)
        /// </summary>
        public Guid? Id { get; set; }

        /// <summary>
        /// Id hợp đồng (nullable)
        /// </summary>
        public Guid? ContractId { get; set; }

        /// <summary>
        /// Số hóa đơn
        /// </summary>
        public string No { get; set; }

        /// <summary>
        /// Ngày phát hành hóa đơn
        /// </summary>
        public DateTime IssueDate { get; set; }

        /// <summary>
        /// Cơ quan thuế
        /// </summary>
        public string? TaxAuthority { get; set; }

        /// <summary>
        /// Đường dẫn tra cứu hóa đơn
        /// </summary>
        public string? LookupUrl { get; set; }

        /// <summary>
        /// Mã tra cứu hóa đơn
        /// </summary>
        public string? LookupCode { get; set; }

        /// <summary>
        /// Tổng tiền trước thuế GTGT
        /// </summary>
        public decimal TotalBeforeVAT { get; set; }

        /// <summary>
        /// Thuế suất GTGT (%)
        /// </summary>
        public decimal VATRate { get; set; }

        /// <summary>
        /// Tiền thuế GTGT
        /// </summary>
        public decimal VATAmount { get; set; }

        /// <summary>
        /// Tổng tiền sau thuế GTGT
        /// </summary>
        public decimal TotalAfterVAT { get; set; }

        /// <summary>
        /// Người ký hóa đơn
        /// </summary>
        public string? Signer { get; set; }

        /// <summary>
        /// Ngày ký hóa đơn
        /// </summary>
        public DateTime? SignedDate { get; set; }

        /// <summary>
        /// Đường dẫn file XML hóa đơn
        /// </summary>
        public string? XmlFilePath { get; set; }

        /// <summary>
        /// Đường dẫn file PDF hóa đơn
        /// </summary>
        public string? PdfFilePath { get; set; }

        /// <summary>
        /// Danh sách hàng hóa dịch vụ
        /// </summary>
        public List<PostInvoiceDetailViewModel> Details { get; set; }
    }
}
