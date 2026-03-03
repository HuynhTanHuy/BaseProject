using MDM.BVCR.Utility.Enums.Equipments;

namespace MDM.BVCR.Domain.PostViewModels.Storages;

public class PostGoodsReceivedNoteMaterialViewModel
{
    /// <summary>
    /// Id vật tư không tiêu hao
    /// </summary>
    public Guid MaterialId { get; set; }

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