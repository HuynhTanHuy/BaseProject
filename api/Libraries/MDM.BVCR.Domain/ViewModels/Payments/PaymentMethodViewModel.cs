namespace MDM.BVCR.Domain.ViewModels.Payments
{
    public class PaymentMethodViewModel : ViewModelEntityNotDelete
    {
        public string Code { get; set; }
        /// <summary>
        /// Tên phương thức thanh toán
        /// </summary>
        public string Name { get; set; }
      
        /// <summary>
        /// Id hợp đồng
        /// </summary>
        public Guid ContractId { get; set; }

        /// <summary>
        /// Id yêu cầu thanh toán
        /// </summary>
        public Guid PaymentRequestId { get; set; }
    }
}
