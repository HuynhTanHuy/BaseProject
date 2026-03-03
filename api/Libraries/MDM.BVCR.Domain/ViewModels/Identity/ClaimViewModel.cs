namespace MDM.BVCR.Domain.ViewModels.Identity
{
    public class ClaimViewModel
    {
        public int Id { get; set; }
        public Guid RoleId { get; set; }
        public string RoleName { get; set; }
        public string Type { get; set; }
        public string Value { get; set; }
    }
}
