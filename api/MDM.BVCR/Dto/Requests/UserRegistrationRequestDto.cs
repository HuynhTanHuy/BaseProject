using System.ComponentModel.DataAnnotations;

namespace MDM.BVCR.Dto.Requests
{
    public class UserRegistrationRequestDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string UserName { get; set; }

        [Required]
        [RegularExpression(@"^(\+?[1-9]\d{1,14}|0\d{9,10})$", ErrorMessage = "Số điện thoại không đúng định dạng!")]
        public string PhoneNumber { get; set; }

        [Required]
        public string Password { get; set; }
    }
}
