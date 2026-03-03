namespace MDM.BVCR.Domain.ViewModels.Equipments
{
    public class EquipmentTypeViewModel : ViewModelEntity
    {
        /// <summary>
        /// Mã loại thiết bị
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// Tên loại thiết bị
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Ghi chú
        /// </summary>
        public string Note { get; set; }

        public bool IsUsing { get; set; }
    }
}
