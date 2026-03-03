using MDM.BVCR.Domain.ViewModels.Hospitals;
using MDM.BVCR.Domain.ViewModels.Identity;

namespace MDM.BVCR.Dto.Responses
{
    public class AuthResponse : Response
    {
        public AuthResult Result { get; set; }
    }

    public class AuthResult
    {
        public string Token { get; set; }
        public Guid UserId { get; set; }
        public StaffViewModel Staff { get; set; }
        public List<RolesViewModel> RoleList { get; set; }
    }
}
