using MDM.BVCR.Core.Models.Files;
using MDM.BVCR.Core.Models.Hospitals;
using MDM.BVCR.Utility.Enums.Storages;

namespace MDM.BVCR.Core.Models.Storages
{
    /// <summary>
    /// Thanh lý
    /// </summary>
    public class Liquidation : AuditedEntityUser
    {
        /// <summary>
        /// Mã 
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// Tên
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Thời gian lãnh đạo phòng xác nhận
        /// </summary>
        public DateTime? DepartmentLeaderConfirmationDate { get; set; }

        /// <summary>
        /// Id lãnh đạo phòng duyệt
        /// </summary>
        public Guid? DepartmentLeaderId { get; set; }

        /// <summary>
        /// Lãnh đạo phòng duyệt
        /// </summary>
        public virtual Staff DepartmentLeader { get; set; }

        /// <summary>
        /// Lý do không duyệt
        /// </summary>
        public string RejectionReason { get; set; }

        /// <summary>
        /// Thời gian không duyệt
        /// </summary>
        public DateTime? RejectionDate { get; set; }

        /// <summary>
        /// Thời gian lãnh đạo bệnh viện phê duyệt
        /// </summary>
        public DateTime? HospitalLeaderConfirmationDate { get; set; }

        /// <summary>
        /// Thời gian gửi bộ
        /// </summary>
        public DateTime? SendingToTheMinistryDate { get; set; }

        /// <summary>
        /// Thời gian bộ phê duyệt
        /// </summary>
        public DateTime? MinistryApprovalDate { get; set; }

        /// <summary>
        /// Thời gian thành lập hội đồng 
        /// </summary>
        public DateTime? CouncilEstablishmentDate { get; set; }

        /// <summary>
        /// Thời gian thẩm định giá
        /// </summary>
        public DateTime? ValuationDate { get; set; }

        /// <summary>
        /// Thời gian làm hợp đồng
        /// </summary>
        public DateTime? ContractDate { get; set; }

        /// <summary>
        /// Thời gian bàn giao
        /// </summary>
        public DateTime? HandoverDate { get; set; }

        /// <summary>
        /// Thời gian thanh lý hợp đồng
        /// </summary>
        public DateTime? ContractLiquidationDate { get; set; }

        /// <summary>
        /// Hội đồng thanh lý
        /// </summary>
        public string LiquidationCouncil { get; set; }

        /// <summary>
        /// Trạng thái thanh lý
        /// </summary>
        public LiquidationStatus Status { get; set; }

        /// <summary>
        /// Id phân loại thanh lý
        /// </summary>
        public Guid LiquidationTypeId { get; set; }

        /// <summary>
        /// Phân loại thanh lý
        /// </summary>
        public virtual LiquidationType LiquidationType { get; set; }

        /// <summary>
        /// Danh sách thiết bị
        /// </summary>
        public virtual ICollection<LiquidationEquipment> Equipments { get; set; }

        /// <summary>
        /// Danh sách tài liệu
        /// </summary>
        public virtual ICollection<LiquidationFile> Files { get; set; }

        public Liquidation()
        {
            Equipments = [];
            Files = [];
        }
    }
}
