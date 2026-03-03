using MDM.BVCR.Core.Interfaces;

namespace MDM.BVCR.Core.Models.Equipments
{
    /// <summary>
    /// Danh mục kiểm tra riêng từng thiết bị
    /// </summary>
    public class EquipmentChecklist : AuditedEntityUser, IIsUsing
    {
        /// <summary>
        /// Id thiết bị
        /// </summary>
        public Guid EquipmentId { get; set; }


        /// <summary>
        /// Thiết bị
        /// </summary>
        public virtual Equipment Equipment { get; set; }

        /// <summary>
        /// Id danh mục kiểm tra
        /// </summary>
        public Guid? ChecklistId { get; set; }

        /// <summary>
        /// Danh mục kiểm tra
        /// </summary>
        public virtual Checklist Checklist { get; set; }

        /// <summary>
        /// Nội dung
        /// </summary>
        public string Content { get; set; }

        public bool IsUsing { get; set; }
    }
}
