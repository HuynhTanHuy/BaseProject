using System.ComponentModel.DataAnnotations;

namespace MDM.BVCR.Core.Models.Storages;

/// <summary>
/// Kho
/// </summary>
public class Storage : AuditedEntity
{
    /// <summary>
    /// Mã kho
    /// </summary>       
    [Required]
    public string Code { get; set; }

    /// <summary>
    /// Tên kho
    /// </summary>
    [Required]
    public string Name { get; set; }

    /// <summary>
    /// Tên người quản lí
    /// </summary>
    [Required]
    public string Management { get; set; }

    /// <summary>
    /// Tiền tố mã phiếu nhập
    /// </summary>       
    [Required]
    [StringLength(10, MinimumLength = 0)]
    public string GoodsReceivedNotePrefix { get; set; }
    /// <summary>
    /// Tiền tố mã phiếu xuất
    /// </summary>       
    [Required]
    [StringLength(10, MinimumLength = 0)]
    public string GoodsDeliveryNotePrefix { get; set; }
}