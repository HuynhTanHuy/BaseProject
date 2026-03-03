namespace MDM.BVCR.Domain.ViewModels.Hospitals
{
    public class GroupViewModel : ViewModelEntity
    {
        /// <summary>
        /// Mã tổ
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// Tên tổ
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Ghi chú
        /// </summary>
        public string Note { get; set; }
    }
}
