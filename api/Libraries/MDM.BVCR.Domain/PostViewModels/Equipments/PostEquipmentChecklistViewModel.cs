namespace MDM.BVCR.Domain.PostViewModels.Equipments
{
    public class PostEquipmentChecklistViewModel
    {
        /// <summary>
        /// Id thiết bị
        /// </summary>
        public Guid EquipmentId { get; set; }

        /// <summary>
        /// Id danh mục kiểm tra
        /// </summary>
        public Guid? ChecklistId { get; set; }


        public DateTime CreateDate { get; set; }

        /// <summary>
        /// Nội dung
        /// </summary>
        public string Content { get; set; }

        /// <summary>
        /// Đã được sử dụng
        /// </summary>
        public bool IsUsing { get; set; }
    }
}
