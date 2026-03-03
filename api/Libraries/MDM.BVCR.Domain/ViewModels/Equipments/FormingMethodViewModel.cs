namespace MDM.BVCR.Domain.ViewModels.Equipments
{
    public class FormingMethodViewModel : ViewModelEntity
    {
        /// <summary>
        /// Mã phương thức hình thành
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// Tên phương thức hình thành
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Ghi chú
        /// </summary>
        public string Note { get; set; }

        public bool IsUsing { get; set; }
    }
}
