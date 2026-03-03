using MDM.BVCR.Utility.Enums.Storages;

namespace MDM.BVCR.Domain.ViewModels.Storages
{
    public class PurchaseProposalFormDetailViewModel : ViewModelEntityUser
    {
       /// <summary>
        /// Id Phiếu đề nghị mua sắm
        /// </summary>
        public Guid PurchaseProposalFormId { get; set; }

        /// <summary>
        /// Id nhóm thiết bị
        /// </summary>
        public Guid? EquipmentGroupId { get; set; }
        
        /// <summary>
        /// Tên nhóm thiết bị
        /// </summary>
        public string EquipmentGroupName { get; set; }
        
        /// <summary>
        /// Id nhóm vật tư không tiêu hao
        /// </summary>
        public Guid? MaterialGroupId { get; set; }

        /// <summary>
        /// Tên nhóm vật tư không tiêu hao
        /// </summary>
        public string MaterialGroupName { get; set; }
        
        /// <summary>
        /// Id nhóm vật tư tiêu hao
        /// </summary>
        public Guid? ConsumableMaterialGroupId { get; set; }
        
        /// <summary>
        /// Tên nhóm vật tư tiêu hao
        /// </summary>
        public string ConsumableMaterialGroupName { get; set; }
        
        /// <summary>
        /// Id nhóm dịch vụ
        /// </summary>
        public Guid? ExpenseGroupId { get; set; }
        
        /// <summary>
        /// Ten nhóm dịch vụ
        /// </summary>
        public string ExpenseGroupName { get; set; }
        
        /// <summary>
        /// Số lượng
        /// </summary>
        public int Quantity { get; set; }
        
        /// <summary>
        /// Thương hiệu
        /// </summary>
        public string Brand { get; set; }
        
        /// <summary>
        /// Hãng sx
        /// </summary>
        public string Manufacturer { get; set; }
        
        /// <summary>
        /// Xuất xứ
        /// </summary>
        public string Origin { get; set; }
        
        /// <summary>
        /// Mô tả kỹ thuật
        /// </summary>
        public string TechnicalDescription { get; set; }
        
        /// <summary>
        /// Id chi tiết gói thầu
        /// </summary>
        public Guid? BiddingPackageDetailId { get; set; }
    }
}
