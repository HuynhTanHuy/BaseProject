namespace MDM.BVCR.Domain.ViewModels.Patients
{
    public class ServiceGroupViewModel : ViewModelEntityId
    {
        /// <summary>
        /// Mã nhóm dịch vụ
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// Tên nhóm dịch vụ
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Ghi chú
        /// </summary>
        public string Note { get; set; }

        public bool IsUsing { get; set; }
    }
}
