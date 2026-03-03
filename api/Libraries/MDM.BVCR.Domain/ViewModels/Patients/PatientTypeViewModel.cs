namespace MDM.BVCR.Domain.ViewModels.Patients
{
    public class PatientTypeViewModel : ViewModelEntityId
    {
        /// <summary>
        /// Mã đối tượng
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// Tên đối tượng
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Ghi chú
        /// </summary>
        public string Note { get; set; }

        public bool IsUsing { get; set; }
    }
}
