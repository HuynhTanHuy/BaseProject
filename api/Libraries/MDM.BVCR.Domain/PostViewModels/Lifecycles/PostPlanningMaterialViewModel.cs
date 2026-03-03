namespace MDM.BVCR.Domain.PostViewModels.Lifecycles
{
    public class PostPlanningMaterialViewModel
    {
        /// <summary>
        /// Id Vật tư không tiêu hao
        /// </summary>
        public Guid MaterialId { get; set; }
        /// <summary>
        /// Số lượng dự kiến
        /// </summary>
        public int PlanningQuantity { get; set; }

        /// <summary>
        /// Ghi chú
        /// </summary>
        public string Note { get; set; }
    }

    public class SettlementPlanningMaterialViewModel
    {
        /// <summary>
        /// Id dự trù vật tư
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Đã sử dụng
        /// </summary>
        public bool IsUsed { get; set; }

        /// <summary>
        /// Trả lại kho
        /// </summary>
        public bool IsReturnedToStorage { get; set; }
    }
}
