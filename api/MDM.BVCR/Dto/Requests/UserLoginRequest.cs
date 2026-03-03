using System.ComponentModel.DataAnnotations;

namespace MDM.BVCR.Dto.Requests
{
    public class UserLoginRequest
    {
        [Required]
        public string Username { get; set; }

        [Required]
        public string Password { get; set; }
    }
}
