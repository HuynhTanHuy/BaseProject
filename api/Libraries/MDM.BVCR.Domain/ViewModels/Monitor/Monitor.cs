namespace MDM.BVCR.Domain.ViewModels.Monitor
{
    public class MonitorDeviceViewModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }

        // list file gắn với monitor
        public List<FileWordViewModel> Files { get; set; } = new();
    }
}
