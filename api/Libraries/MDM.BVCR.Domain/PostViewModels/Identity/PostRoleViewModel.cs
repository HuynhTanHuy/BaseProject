namespace MDM.BVCR.Domain.PostViewModels.Identity
{
    public class PostRoleViewModel
    {
        public Guid RoleId { get; set; }
        public string Name { get; set; }

        public bool IsDefault { get; set; }
    }

    public class InputRoleViewModel
    {
        public Guid RoleId { get; set; }
        public string Name { get; set; }
    }
}
