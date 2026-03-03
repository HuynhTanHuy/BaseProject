using MDM.BVCR.Utility.Enums.Equipments;

namespace MDM.BVCR.Domain.ViewModels.Storages;

public class GoodsDeliveryNoteMaterialViewModel : ViewModelEntityId
{
    /// <summary>
    /// Id phiếu xuất kho
    /// </summary>
    public Guid GoodsReceivedNoteId { get; set; }

    /// <summary>
    /// Id vật tư không tiêu hao
    /// </summary>
    public Guid MaterialId { get; set; }
    public string MaterialCode { get; set; }

    /// <summary>
    /// Vật tư không tiêu hao
    /// </summary>
    public string MaterialName { get; set; }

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