namespace MDM.BVCR.Domain.PostViewModels.Identity
{
    public class PostClaimViewModel
    {
        public Guid RoleId { get; set; }
        public List<string> Values { get; set; } = [];
    }
}
