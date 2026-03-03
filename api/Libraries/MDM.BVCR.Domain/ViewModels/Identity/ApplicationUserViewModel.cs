namespace MDM.BVCR.Domain.ViewModels.Identity
{
    public class ApplicationUserViewModel : ViewModelEntity
    {
        public string UserName { get; set; }

        public string Email { get; set; }

        public string ConcurrencyStamp { get; set; }

        public string PhoneNumber { get; set; }

        public DateTimeOffset? LockoutEnd { get; set; }

        public bool LockoutEnabled { get; set; }
        public int LoginCount { get; set; }
        public DateTime? LastLoginTime { get; set; }
        public DateTime? LastLogoutTime { get; set; }
    }
}
