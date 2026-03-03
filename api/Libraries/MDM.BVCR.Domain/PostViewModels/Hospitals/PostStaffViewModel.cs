using MDM.BVCR.Utility.Enums.Files;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace MDM.BVCR.Domain.PostViewModels.Hospitals
{
    public class PostStaffViewModel
    {
        /// <summary>
        /// Mã
        /// </summary>
        [Required]
        [StringLength(20, MinimumLength = 0)]
        public string Code { get; set; }

        /// <summary>
        /// Tên
        /// </summary>
        [Required]
        [StringLength(100, MinimumLength = 0)]
        public string Name { get; set; }

        /// <summary>
        /// Id khoa phòng
        /// </summary>
        public Guid DepartmentId { get; set; }

        /// <summary>
        /// Id tổ
        /// </summary>
        public Guid? GroupId { get; set; }

        /// <summary>
        /// Id chức vụ
        /// </summary>
        public Guid PositionId { get; set; }

        /// <summary>
        /// Id tài khoản
        /// </summary>
        public Guid? UserId { get; set; }

        /// <summary>
        /// Ảnh đại diện
        /// </summary>
        public IFormFile File { get; set; }

        [Required]
        [StringLength(1, MinimumLength =0)]
        public string Gender { get; set; }
        public bool IsEngineer { get; set; }
    }

    public class UpdateStaffInfoViewModel
    {
        /// <summary>
        /// Số điện thoại
        /// </summary>
        [RegularExpression(@"^(\+?[1-9]\d{1,14}|0\d{9,10})$", ErrorMessage = "Số điện thoại không đúng định dạng!")]
        public string PhoneNumber { get; set; }

        /// <summary>
        /// Ảnh đại diện
        /// </summary>
        public string File { get; set; }
    }
}
