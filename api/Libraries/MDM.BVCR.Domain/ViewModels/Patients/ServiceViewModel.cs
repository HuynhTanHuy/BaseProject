namespace MDM.BVCR.Domain.ViewModels.Patients
{
    public class ServiceViewModel : ViewModelEntityId
    {
        /// <summary>
        /// Mã
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// Tên
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Cấp
        /// </summary>
        public int Level { get; set; }

        /// <summary>
        /// Id cấp trên
        /// </summary>
        public Guid? ParentId { get; set; }

        /// <summary>
        /// Id nhóm dịch vụ
        /// </summary>
        public Guid ServiceGroupId { get; set; }

        /// <summary>
        /// Id loại dịch vụ
        /// </summary>
        public Guid ServiceTypeId { get; set; }

        /// <summary>
        /// Id nhóm mẫu kết quả
        /// </summary>
        public Guid ResultTemplateId { get; set; }

        /// <summary>
        /// Ghi chú
        /// </summary>
        public string Note { get; set; }

        /// <summary>
        /// Mã dùng chung
        /// </summary>
        public string SharedCode { get; set; }

        /// <summary>
        /// Code Hierarchy
        /// </summary>
        public string CodeHierarchy { get; set; }

        /// <summary>
        /// Số thứ tự
        /// </summary>
        public int OrderNumber { get; set; }

        public bool IsUsing { get; set; }
    }
}
