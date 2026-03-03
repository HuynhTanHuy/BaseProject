using MDM.BVCR.Utility.Enums.Storages;
using System.ComponentModel.DataAnnotations;

namespace MDM.BVCR.Domain.PostViewModels.Storages
{
    public class PostPurchaseProposalFormDetailViewModel
    {
        /// <summary>
        /// Id nhóm thiết bị
        /// </summary>
        public Guid? EquipmentGroupId { get; set; }

        /// <summary>
        /// Id nhóm vật tư không tiêu hao
        /// </summary>
        public Guid? MaterialGroupId { get; set; }

        /// <summary>
        /// Id nhóm vật tư tiêu hao
        /// </summary>
        public Guid? ConsumableMaterialGroupId { get; set; }

        /// <summary>
        /// Id nhóm dịch vụ
        /// </summary>
        public Guid? ExpenseGroupId { get; set; }
        
        /// <summary>
        /// Số lượng
        /// </summary>
        public int Quantity { get; set; }
        
        /// <summary>
        /// Thương hiệu
        /// </summary>
        [StringLength(512)]
        public string Brand { get; set; }
        
        /// <summary>
        /// Hãng sx
        /// </summary>
        [StringLength(512)]
        public string Manufacturer { get; set; }
        
        /// <summary>
        /// Xuất xứ
        /// </summary>
        [StringLength(512)]
        public string Origin { get; set; }
        
        /// <summary>
        /// Mô tả kỹ thuật
        /// </summary>
        public string TechnicalDescription { get; set; }
    }
}
