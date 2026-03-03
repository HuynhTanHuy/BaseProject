using MDM.BVCR.Core.Models.Equipments;

namespace MDM.BVCR.Core.Models.Patients
{
    /// <summary>
    /// Thiết bị được bệnh nhân sử dụng
    /// </summary>
    public class PatientServiceEquipment : Entity
    {
        /// <summary>
        /// Id dịch vụ được bệnh nhân sử dụng
        /// </summary>
        public Guid PatientAssignedServiceId { get; set; }

        /// <summary>
        ///  Id thiết bị
        /// </summary>
        public Guid EquipmentId { get; set; }
        public virtual Equipment Equipment { get; set; }

        /// <summary>
        /// Id người thêm
        /// </summary>
        public Guid CreatorId { get; set; }

        /// <summary>
        /// Thời gian thêm
        /// </summary>
        public DateTime CreateDate { get; set; }
    }
}
