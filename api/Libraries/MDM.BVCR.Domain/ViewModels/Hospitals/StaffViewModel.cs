namespace MDM.BVCR.Domain.ViewModels.Hospitals
{
    public class StaffViewModel : ViewModelEntity
    {
        /// <summary>
        /// Mã nhân viên
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// Tên nhân viên
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Id khoa phòng
        /// </summary>
        public Guid DepartmentId { get; set; }

        /// <summary>
        /// Tên khoa phòng
        /// </summary>
        public string DepartmentName { get; set; }

        /// <summary>
        /// Id tổ
        /// </summary>
        public Guid? GroupId { get; set; }

        /// <summary>
        /// Tên tổ
        /// </summary>
        public string GroupName { get; set; }

        /// <summary>
        /// Id Chức vụ
        /// </summary>
        public Guid PositionId { get; set; }

        /// <summary>
        /// Tên chức vụ
        /// </summary>
        public string PositionName { get; set; }

        /// <summary>
        /// Id tài khoản
        /// </summary>
        public Guid? UserId { get; set; }

        /// <summary>
        /// Tên tài khoản
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// Email
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// Số điện thoại
        /// </summary>
        public string PhoneNumber { get; set; }

        /// <summary>
        /// Ảnh đại diện
        /// </summary>
        public string Image { get; set; }
        public bool IsEngineer { get; set; }

        public string Gender { get; set; }
    }
}
