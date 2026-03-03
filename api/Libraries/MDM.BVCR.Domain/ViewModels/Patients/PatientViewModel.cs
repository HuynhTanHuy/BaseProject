namespace MDM.BVCR.Domain.ViewModels.Patients
{
    public class PatientViewModel : ViewModelEntityId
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
    }
}
