namespace MDM.BVCR.Domain.ViewModels.Monitor
{
    public class FileWordMonitorViewModel
    {
        public Guid Id { get; set; }
        public Guid FileWordId { get; set; }
        public Guid MonitorDeviceId { get; set; }

        public FileWordViewModel FileWord { get; set; }
        public MonitorDeviceViewModel MonitorDevice { get; set; }
    }
}
