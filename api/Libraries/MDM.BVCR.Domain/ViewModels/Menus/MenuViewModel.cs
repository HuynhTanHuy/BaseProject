namespace MDM.BVCR.Domain.ViewModels.Menus
{
    public class MenuViewModel : ViewModelEntityId
    {
        public string Name { get; set; }
        public string Note { get; set; }
        public string Icon { get; set; }
        public string Route { get; set; }
        public Guid? ParentsId { get; set; }
        public Guid? MedicalSuppliesId { get; set; }
        public int Order { get; set; }
        public bool IsWeb { get; set; }
        public List<MenuViewModel> Children { get; set; }
    }
}
