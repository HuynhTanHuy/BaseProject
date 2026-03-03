namespace MDM.BVCR.Domain.ViewModels.Hospitals
{
    public class PositionViewModel : ViewModelEntity
    {
        /// <summary>
        /// Mã chức vụ
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// Tên chức vụ
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Ghi chú
        /// </summary>
        public string Note { get; set; }
    }
}
