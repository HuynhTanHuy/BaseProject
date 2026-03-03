namespace MDM.BVCR.Domain.ViewModels.Contracts
{
    public class ContractTypeViewModel : ViewModelEntity
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string Note { get; set; }
        public bool IsUsing { get; set; }
    }
}
