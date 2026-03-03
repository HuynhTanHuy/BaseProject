namespace MDM.BVCR.Domain.PostViewModels.Equipments;

public class PostLendingUnitViewModel
{
    /// <summary>
    /// Id thiết bị
    /// </summary>
    public Guid EquipmentId { get; set; }

    /// <summary>
    /// Id đối tác
    /// </summary>
    public Guid SupplierId { get; set; }

    /// <summary>
    /// Ghi chú
    /// </summary>
    public string Note { get; set; }

    /// <summary>
    /// Ngày kí
    /// </summary>
    public DateTime? SigningDate { get; set; }

    /// <summary>
    /// Số hợp đồng
    /// </summary>
    public string Number { get; set; }

    /// <summary>
    /// Từ ngày
    /// </summary>
    public DateTime From { get; set; }

    /// <summary>
    /// Đến ngày
    /// </summary>
    public DateTime To { get; set; }

    /// <summary>
    /// Hiệu lực
    /// </summary>
    public bool IsValidity { get; set; }
}