
using System.ComponentModel.DataAnnotations;

namespace MDM.BVCR.Domain.ViewModels.Equipments
{
    public class EquipmentChecklistViewModel : ViewModelEntityUser
    {
        /// <summary>
        /// Id thiết bị
        /// </summary>
        public Guid EquipmentId { get; set; }

        /// <summary>
        /// Mã danh mục
        /// </summary>
        public List<string> ChecklistCode { get; set; }
        /// <summary>
        /// Mã quản lí thiết bị
        /// </summary>
        
        public string EquipmentCode { get; set; }

        /// <summary>
        /// Tên thiết bị
        /// </summary>
        public string EquipmentName { get; set; }

        /// <summary>
        /// Id danh mục kiểm tra
        /// </summary>
        //public Guid? ChecklistId { get; set; }
        public List<Guid?> ChecklistId { get; set; }
        /// <summary>
        /// Danh mục kiểm tra chung
        /// </summary>
        //public string ChecklistName { get; set; }
        //public string ChecklistNote { get; set; }
        public List<string> ChecklistName { get; set; }
        public List<string> ChecklistNote { get; set; }

        public List<Guid> EquipmentChecklistId { get; set; }
        /// <summary>
        /// Nội dung
        /// </summary>
        //public string Content { get; set; }
        public List<string> Content { get; set; }

        /// <summary>
        /// Đã được sử dụng
        /// </summary>
        public bool IsUsing { get; set; }

        /// <summary>
        /// Số lượng checklist cho thiết bị
        /// </summary>
        public int ChecklistCount { get; set; }

        public DateTime CreateDate { get; set; } 

    }
}
