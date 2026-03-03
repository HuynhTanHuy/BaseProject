namespace MDM.BVCR.Domain.ViewModels.Equipments
{
    public class ChecklistViewModel : ViewModelEntityUser
    {
        /// <summary>
        /// Mã danh mục kiểm tra
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// Tên danh mục kiểm tra
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Ghi chú
        /// </summary>
        public string Note { get; set; }

        public bool IsUsing { get; set; }
    }
}
