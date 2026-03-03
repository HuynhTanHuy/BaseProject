namespace MDM.BVCR.Domain.PostViewModels.Lifecycles
{
    public class PostMaintenanceHitChecklistViewModel
    {
        /// <summary>
        /// Id Danh mục kiểm tra riêng thiết bị
        /// </summary>
        public Guid EquipmentChecklistId { get; set; }

        /// <summary>
        /// Đã kiểm tra
        /// </summary>
        public bool IsChecked { get; set; }

        /// <summary>
        /// Được thông qua
        /// </summary>
        public bool IsPassed { get; set; }

        /// <summary>
        /// Ghi chú
        /// </summary>
        public string? Note { get; set; }
        public Guid? MaintenanceHitId { get; set; }
    }
}
