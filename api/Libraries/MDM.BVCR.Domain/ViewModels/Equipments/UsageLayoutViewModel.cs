namespace MDM.BVCR.Domain.ViewModels.Equipments
{
    public class UsageLayoutViewModel : ViewModelEntity
    {
        /// <summary>
        /// Mã hình thức bố trí sử dụng
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// Tên hình thức bố trí sử dụng
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Ghi chú
        /// </summary>
        public string Note { get; set; }

        public bool IsUsing { get; set; }
    }
}
