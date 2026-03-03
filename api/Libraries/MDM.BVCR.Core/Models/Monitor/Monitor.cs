namespace MDM.BVCR.Core.Models.Monitor
{
    /// <summary>
    /// Bảng Monitor
    /// </summary>
    public class MonitorDevice : Entity
    {
        public string Name { get; set; }

        // Quan hệ nhiều-nhiều với FileWord
        public virtual ICollection<FileWordMonitor> FileWordMonitors { get; set; }
    }
}
