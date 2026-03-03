using MDM.BVCR.Utility.Enums.Files;
using Microsoft.AspNetCore.Http;

namespace MDM.BVCR.Domain.PostViewModels.Files
{
    public class PostUploadFileViewModel
    {
        /// <summary>
        /// Tóm tắt
        /// </summary>
        public string Summary { get; set; }

        /// <summary>
        /// File upload qua IFormFile
        /// </summary>
        public IFormFile File { get; set; }
        public string FileBase64 { get; set; }

        /// <summary>
        /// File upload qua đường dẫn
        /// </summary>
        public string FilePath { get; set; }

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


    public class PostUploadFilesViewModel
    {
        /// <summary>
        /// Tóm tắt
        /// </summary>
        public string Summary { get; set; }

        /// <summary>
        /// File upload
        /// </summary>
        public List<IFormFile> Files { get; set; }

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
