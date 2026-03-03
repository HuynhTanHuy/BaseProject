namespace MDM.BVCR.Domain.ViewModels.Lifecycles
{
    public class PlanningMaterialViewModel : ViewModelEntity
    {
        /// <summary>
        /// Id dự trừ vật tư
        /// </summary>
        public Guid RepairPlanningId { get; set; }

        /// <summary>
        /// Id Vật tư không tiêu hao
        /// </summary>
        public Guid MaterialId { get; set; }

        /// <summary>
        /// Vật tư không tiêu hao
        /// </summary>
        public string MaterialName { get; set; }

        /// <summary>
        /// Số lượng dự kiến
        /// </summary>
        public int PlanningQuantity { get; set; }
        /// <summary>
        /// Ghi chú
        /// </summary>
        public string Note { get; set; }

        /// <summary>
        /// Đã xuất kho
        /// </summary>
        public bool IsDelivered { get; set; }

        /// <summary>
        /// Đã sử dụng
        /// </summary>
        public bool IsUsed { get; set; }

        /// <summary>
        /// Đã trả lại kho
        /// </summary>
        public bool IsReturnedToStorage { get; set; }
        
        /// <summary>
        /// Id chi tiết gói thầu
        /// </summary>
        public Guid? BiddingPackageDetailId { get; set; }
    }
}
