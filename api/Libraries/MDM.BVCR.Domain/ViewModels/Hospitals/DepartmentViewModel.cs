namespace MDM.BVCR.Domain.ViewModels.Hospitals
{
    public class DepartmentViewModel : ViewModelEntity
    {
        /// <summary>
        /// Mã khoa phòng
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// Tên khoa phòng
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Tên lãnh đạo
        /// </summary>
        public string Leader { get; set; }

        /// <summary>
        /// Ghi chú
        /// </summary>
        public string Note { get; set; }

        /// <summary>
        /// Id bệnh viện
        /// </summary>
        public Guid HospitalId { get; set; }

        /// <summary>
        /// Tên bệnh viện
        /// </summary>
        public string HospitalName { get; set; }
    }
}
