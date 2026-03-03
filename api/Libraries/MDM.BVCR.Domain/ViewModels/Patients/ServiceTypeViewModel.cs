namespace MDM.BVCR.Domain.ViewModels.Patients
{
    public class ServiceTypeViewModel : ViewModelEntityId
    {
        /// <summary>
        /// Mã loại dịch vụ
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// Tên loại dịch vụ
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Ghi chú
        /// </summary>
        public string Note { get; set; }

        public bool IsUsing { get; set; }
    }
}
