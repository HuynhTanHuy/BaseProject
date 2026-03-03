namespace MDM.BVCR.Domain.ViewModels.Contracts.Acceptances
{
    public class AcceptanceDetailViewModel : ViewModelEntityNotDelete
    {
        /// <summary>
        /// Id biên bản nghiệm thu
        /// </summary>
        public Guid AcceptanceId { get; set; }

        /// <summary>
        /// Id hạng mục hợp đồng
        /// </summary>
        public Guid ContractItemId { get; set; }

        /// <summary>
        /// Tên danh mục nghiệm thu (tên hạng mục hợp đồng)
        /// </summary>
        public string? ContractItemName { get; set; }

        /// <summary>
        /// Số lượng nghiệm thu
        /// </summary>
        public decimal Quantity { get; set; }

        /// <summary>
        /// Ghi chú
        /// </summary>
        public string? Note { get; set; }

        /// <summary>
        /// Tên nhóm thiết bị
        /// </summary>
        public string? EquipmentGroupName { get; set; }

        /// <summary>
        /// Tên nhóm vật tư không tiêu hao
        /// </summary>
        public string? MaterialGroupName { get; set; }

        /// <summary>
        /// Tên nhóm vật tư tiêu hao
        /// </summary>
        public string? ConsumableMaterialGroupName { get; set; }

        /// <summary>
        /// Tên nhóm dịch vụ
        /// </summary>
        public string? ExpenseGroupName { get; set; }

        /// <summary>
        /// Ghi chú từ ContractDetail
        /// </summary>
        public string? ContractDetailNote { get; set; }
    }
}
