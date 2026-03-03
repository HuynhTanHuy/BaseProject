namespace MDM.BVCR.Domain.PostViewModels.Patients
{
    public class PostPatientServiceEquipmentViewModel
    {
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
