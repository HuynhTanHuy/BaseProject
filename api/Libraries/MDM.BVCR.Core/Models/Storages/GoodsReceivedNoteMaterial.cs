using MDM.BVCR.Core.Models.Equipments;
using MDM.BVCR.Utility.Enums.Equipments;

namespace MDM.BVCR.Core.Models.Storages;

/// <summary>
/// Vật tư không tiêu hao nhập kho
/// </summary>
public class GoodsReceivedNoteMaterial : Entity
{
    /// <summary>
    /// Id phiếu nhập kho
    /// </summary>
    public Guid GoodsReceivedNoteId { get; set; }

    /// <summary>
    /// Id vật tư không tiêu hao
    /// </summary>
    public Guid MaterialId { get; set; }

    /// <summary>
    /// Vật tư không tiêu hao
    /// </summary>
    public virtual Material Material { get; set; }

    /// <summary>
    /// Tình trạng vật tư không tiêu hao
    /// </summary>
    public MaterialCondition? Condition { get; set; }

    /// <summary>
    /// Số lượng
    /// </summary>
    public int Quantity { get; set; }
        
    /// <summary>
    /// Đã được bàn giao
    /// </summary>
    public bool IsHandedOver { get; set; }
}