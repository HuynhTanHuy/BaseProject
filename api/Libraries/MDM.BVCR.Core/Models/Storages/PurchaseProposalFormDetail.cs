using MDM.BVCR.Core.Models.BiddingPackages;
using MDM.BVCR.Core.Models.Equipments;
using MDM.BVCR.Core.Models.Expenses;
using MDM.BVCR.Core.Models.Hospitals;
using MDM.BVCR.Core.Models.Patients;
using MDM.BVCR.Utility.Enums.Storages;
using System.ComponentModel.DataAnnotations;

namespace MDM.BVCR.Core.Models.Storages
{
    /// <summary>
    /// Phiếu đề nghị mua hàng chi tiết
    /// </summary>
    public class PurchaseProposalFormDetail : AuditedEntityUser
    {
        /// <summary>
        /// Id Phiếu đề nghị mua sắm
        /// </summary>
        [Required]
        public Guid PurchaseProposalFormId { get; set; }


        /// <summary>
        /// Phiếu đề nghị mua sắm
        /// </summary>
        public virtual PurchaseProposalForm PurchaseProposalForm { get; set; }

        /// <summary>
        /// Id nhóm thiết bị
        /// </summary>
        public Guid? EquipmentGroupId { get; set; }

        /// <summary>
        /// Nhóm thiết bị
        /// </summary>
        public virtual EquipmentGroup EquipmentGroup { get; set; }

        /// <summary>
        /// Id nhóm vật tư không tiêu hao
        /// </summary>
        public Guid? MaterialGroupId { get; set; }

        /// <summary>
        /// Nhóm vật tư không tiêu hao
        /// </summary>
        public virtual MaterialGroup MaterialGroup { get; set; }

        /// <summary>
        /// Id nhóm vật tư tiêu hao
        /// </summary>
        public Guid? ConsumableMaterialGroupId { get; set; }

        /// <summary>
        /// Nhóm vật tư tiêu hao
        /// </summary>
        public virtual ConsumableMaterialGroup ConsumableMaterialGroup { get; set; }

        /// <summary>
        /// Id nhóm dịch vụ
        /// </summary>
        public Guid? ExpenseGroupId { get; set; }

        /// <summary>
        /// Nhóm dịch vụ
        /// </summary>
        public virtual ExpenseGroup ExpenseGroup { get; set; }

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
        public Guid? BiddingPackageDetailId { get; set; }
        public virtual BiddingPackageDetail BiddingPackageDetail { get; set; }
    }
}
