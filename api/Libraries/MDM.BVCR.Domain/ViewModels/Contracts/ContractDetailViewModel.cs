using MDM.BVCR.Core.Models.Contract;

namespace MDM.BVCR.Domain.ViewModels.Contracts
{
    public class ContractDetailViewModel : ViewModelEntityNotDelete
    {
        /// <summary>
        /// Id hợp đồng
        /// </summary>
        public Guid ContractId { get; set; }
        public string ContractNo { get; set; }
        public Guid? BiddingPackageDetailId { get; set; }

        /// <summary>
        /// Số lượng theo hợp đồng
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// Đơn giá
        /// </summary>
        public decimal UnitPrice { get; set; }

        /// <summary>
        /// Thành tiền sau VAT
        /// </summary>
        public decimal AmountAfterVAT { get; set; }

        /// <summary>
        /// Ghi chú
        /// </summary>
        public string Note { get; set; }
        public string TechnicalSpec { get; set; }

        /// <summary>
        /// Nhóm thiết bị
        /// </summary>
        public Guid? EquipmentGroupId { get; set; }
        public string EquipmentGroupCode { get; set; }
        public string EquipmentGroupName { get; set; }

        /// <summary>
        /// Id nhóm vật tư không tiêu hao
        /// </summary>
        public Guid? MaterialGroupId { get; set; }
        public string MaterialGroupCode { get; set; }
        public string MaterialGroupName { get; set; }

        /// <summary>
        /// Id nhóm vật tư tiêu hao
        /// </summary>
        public Guid? ConsumableMaterialGroupId { get; set; }
        public string ConsumableMaterialGroupCode { get; set; }
        public string ConsumableMaterialGroupName { get; set; }

        /// <summary>
        /// Id nhóm dịch vụ
        /// </summary>
        public Guid? ExpenseGroupId { get; set; }
        public string ExpenseGroupCode { get; set; }
        public string ExpenseGroupName { get; set; }

        public Guid? DetailGroupId { get; set; }
        public string DetailGroupName { get; set; }

        public bool IsAcceptanceDetail { get; set; }
        public bool IsLiquidationContractDetail { get; set; }
    }
}
