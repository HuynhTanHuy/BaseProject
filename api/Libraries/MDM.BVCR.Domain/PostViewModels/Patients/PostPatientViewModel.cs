using MDM.BVCR.Domain.PostViewModels.Equipments;

namespace MDM.BVCR.Domain.PostViewModels.Patients
{
    public class PostPatientViewModel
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
        /// Dịch vụ được bệnh nhân sử dụng
        /// </summary>
        public List<PostPatientAssignedServiceViewModel> Services { get; set; }
    }
    public class PostPatientServiceViewModel
    {
        public Guid PatientId { get; set; }
        public DateTime ExecutionTime { get; set; }
        public List<PostServiceGroupViewModel> ServiceGroups { get; set; }
    }
    public class PostServiceGroupViewModel
    {
        public Guid ServiceGroupId { get; set; }
        public List<PostServiceViewModel> Services { get; set; }
    }
    public class PostServiceViewModel
    {
        public Guid ServiceId { get; set; }
        public List<PostEquipmentServiceViewModel> Equipments { get; set; }
    }
    public class PostEquipmentServiceViewModel
    {
        public Guid EquipmentId { get; set; }
    }
}
