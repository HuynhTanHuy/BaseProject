namespace MDM.BVCR.Core.Models.Monitor
{
    /// <summary>
    /// Bảng FileWord
    /// </summary>
    public class FileWord : Entity
    {
        /// <summary>
        /// Tên FileWord
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Đường dẫn FileWord
        /// </summary>
        public string Path { get; set; }

        // Quan hệ nhiều-nhiều với Monitor
        public virtual ICollection<FileWordMonitor> FileWordMonitors { get; set; }
    }
}
