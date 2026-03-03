namespace MDM.BVCR.Core.Models.Patients
{
    /// <summary>
    /// Bệnh nhân
    /// </summary>
    public class Patient : Entity
    {
        /// <summary>
        /// Mã bệnh nhân
        /// </summary>
        public string PatientCode { get; set; }

        /// <summary>
        /// Mã nhập viện
        /// </summary>
        public string AdmissionCode { get; set; }

        /// <summary>
        /// Họ tên bệnh nhân
        /// </summary>
        public string PatientFullName { get; set; }

        /// <summary>
        /// Mã y tế
        /// </summary>
        public string MedicalCode { get; set; }

        /// <summary>
        /// Giới tính
        /// </summary>
        public string Gender { get; set; }

        /// <summary>
        /// Năm sinh
        /// </summary>
        public string BirthYear { get; set; }

        /// <summary>
        /// Số thẻ BHYT
        /// </summary>
        public string HealthInsuranceNumber { get; set; }

        /// <summary>
        /// Mã giường bệnh
        /// </summary>
        public string BedCode { get; set; }

        /// <summary>
        /// Id đối tượng
        /// </summary>
        public Guid PatientTypeId { get; set; }

        /// <summary>
        /// Danh sách dịch vụ bệnh nhân đã sử dụng
        /// </summary>
        public virtual ICollection<PatientAssignedService> Services { get; set; }
    }
}
