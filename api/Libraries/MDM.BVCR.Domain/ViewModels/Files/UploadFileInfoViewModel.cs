namespace MDM.BVCR.Domain.ViewModels.Files;

public class UploadFileInfoViewModel
{
    /// <summary>
    /// Id
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Tóm tắt
    /// </summary>
    public string Summary { get; set; }

    /// <summary>
    /// Đường dẫn
    /// </summary>
    public string Uri { get; set; }
}