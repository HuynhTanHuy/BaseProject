namespace MDM.BVCR.Core.Models.Monitor
{
    /// <summary>
    /// Bảng trung gian FileWordMonitor
    /// </summary>
    public class FileWordMonitor : Entity
    {
        public Guid FileWordId { get; set; }
        public virtual FileWord FileWord { get; set; }

        public Guid MonitorDeviceId { get; set; }
        public virtual MonitorDevice MonitorDevice { get; set; }
    }
}
