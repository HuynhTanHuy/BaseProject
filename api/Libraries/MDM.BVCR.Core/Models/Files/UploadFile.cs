using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Utility.Enums.Files;
using System.ComponentModel.DataAnnotations;

namespace MDM.BVCR.Core.Models.Files
{
    /// <summary>
    /// Tài liệu
    /// </summary>
    public class UploadFile : AuditedEntityUser, IIsUsing
    {
        /// <summary>
        /// Tóm tắt
        /// </summary>
        public string Summary { get; set; }

        /// <summary>
        /// Tên
        /// </summary>
        [Required]
        public string Name { get; set; }

        /// <summary>
        /// Tên mở rộng
        /// </summary>
        [Required]
        public string Extension { get; set; }

        /// <summary>
        /// Đường dẫn
        /// </summary>
        [Required]
        public string Path { get; set; }

        /// <summary>
        /// Loại tài liệu
        /// </summary>
        public UploadFileType Type { get; set; }

        /// <summary>
        /// Là ảnh chính
        /// </summary>
        public bool IsMain { get; set; }

        public bool IsUsing { get; set; }
    }
}
