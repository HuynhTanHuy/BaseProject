namespace MDM.BVCR.Domain.ViewModels.Payments
{
    public class PaymentRequestInvoiceViewModel : ViewModelEntityNotDelete
    {
        /// <summary>
        /// Số tiền trả
        /// </summary>
        public decimal PaymentAmount { get; set; }

        /// <summary>
        /// Id yêu cầu thanh toán
        /// </summary>
        public Guid PaymentRequestId { get; set; }

        /// <summary>
        /// Id hóa đơn
        /// </summary>
        public Guid InvoiceId { get; set; }
    }
}
