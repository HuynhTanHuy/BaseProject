namespace MDM.BVCR.Core.Models.Files;

/// <summary>
/// Tài liệu thiết bị
/// </summary>
public class EquipmentFile : Entity
{
    /// <summary>
    /// Id tài liệu
    /// </summary>
    public Guid UploadFileId { get; set; }

    /// <summary>
    /// Tài liệu
    /// </summary>
    public virtual UploadFile UploadFile { get; set; }

    /// <summary>
    /// Id thiết bị
    /// </summary>
    public Guid EquipmentId { get; set; }
}