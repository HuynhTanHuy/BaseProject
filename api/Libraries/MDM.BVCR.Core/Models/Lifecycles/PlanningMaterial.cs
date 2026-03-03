using MDM.BVCR.Core.Models.BiddingPackages;
using MDM.BVCR.Core.Models.Equipments;

namespace MDM.BVCR.Core.Models.Lifecycles
{
    /// <summary>
    /// Dự trù vật tư
    /// </summary>
    public class PlanningMaterial : AuditedEntity
    {
        /// <summary>
        /// Id dự trừ vật tư
        /// </summary>
        public Guid RepairPlanningId { get; set; }
        public virtual RepairPlanning RepairPlanning { get; set; }

        /// <summary>
        /// Id Vật tư không tiêu hao
        /// </summary>
        public Guid? MaterialGroupId { get; set; }

        /// <summary>
        /// Vật tư không tiêu hao
        /// </summary>
        public virtual MaterialGroup MaterialGroup { get; set; }

        /// <summary>
        /// Id Vật tư không tiêu hao
        /// </summary>
        public Guid? MaterialId { get; set; }

        /// <summary>
        /// Vật tư không tiêu hao
        /// </summary>
        public virtual Material Material { get; set; }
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
        public Guid? BiddingPackageDetailId { get; set; }
        public virtual BiddingPackageDetail BiddingPackageDetail { get; set; }
    }
}
