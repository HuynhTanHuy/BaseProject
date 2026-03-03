namespace MDM.BVCR.Domain.PostViewModels.Payments
{
    public class PostPaymentMethodViewModel
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string Note { get; set; }
        public bool IsUsing { get; set; }
    }
}
