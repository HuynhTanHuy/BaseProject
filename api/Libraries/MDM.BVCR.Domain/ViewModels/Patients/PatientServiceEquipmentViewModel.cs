namespace MDM.BVCR.Domain.ViewModels.Patients
{
    public class PatientServiceEquipmentViewModel : ViewModelEntityId
    {
        /// <summary>
        /// Id dịch vụ được bệnh nhân sử dụng
        /// </summary>
        public Guid PatientAssignedServiceId { get; set; }

        /// <summary>
        ///  Id thiết bị
        /// </summary>
        public Guid EquipmentId { get; set; }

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
