using MDM.BVCR.Utility.Enums.Storages;

namespace MDM.BVCR.Domain.PostViewModels.Storages
{
    public class PostLiquidationViewModel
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
        /// Id phân loại thanh lý
        /// </summary>
        public Guid LiquidationTypeId { get; set; }

        /// <summary>
        /// Danh sách thiết bị
        /// </summary>
        public List<PostLiquidationEquipmentViewModel> Equipments { get; set; }
    }

    public class UpdateStatusLiquidationViewModel
    {
        /// <summary>
        /// Trạng thái thanh lý
        /// </summary>
        public LiquidationStatus Status { get; set; }

        /// <summary>
        /// Thời gian lãnh đạo phòng xác nhận
        /// </summary>
        public DateTime? DepartmentLeaderConfirmationDate { get; set; }

        /// <summary>
        /// Id lãnh đạo phòng duyệt
        /// </summary>
        public Guid? DepartmentLeaderId { get; set; }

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
    }
}
