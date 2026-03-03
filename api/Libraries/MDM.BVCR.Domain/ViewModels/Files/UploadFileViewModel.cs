using MDM.BVCR.Utility.Enums.Files;

namespace MDM.BVCR.Domain.ViewModels.Files
{
    public class UploadFileViewModel : ViewModelEntityUser
    {
        /// <summary>
        /// Tóm tắt
        /// </summary>
        public string Summary { get; set; }

        /// <summary>
        /// Tên
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Tên mở rộng
        /// </summary>
        public string Extension { get; set; }

        /// <summary>
        /// Đường dẫn
        /// </summary>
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
