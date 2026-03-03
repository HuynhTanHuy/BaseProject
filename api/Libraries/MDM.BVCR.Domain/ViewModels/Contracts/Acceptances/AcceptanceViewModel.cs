using MDM.BVCR.Core.Models.Contract;

namespace MDM.BVCR.Domain.ViewModels.Contracts.Acceptances
{
    public class AcceptanceViewModel : ViewModelEntityNotDelete
    {
        /// <summary>
        /// Số chứng từ
        /// </summary>
        public string No { get; set; }

        /// <summary>
        /// Tên/Số biên bản nghiệm thu
        /// </summary>
        public string? AcceptanceName { get; set; }

        /// <summary>
        /// Id hợp đồng
        /// </summary>
        public Guid ContractId { get; set; }

        /// <summary>
        /// Mã/Số hợp đồng
        /// </summary>
        public string? ContractNo { get; set; }

        /// <summary>
        /// Tên hợp đồng
        /// </summary>
        public string? ContractName { get; set; }

        /// <summary>
        /// Thời gian thực hiện từ ngày
        /// </summary>
        public DateTime? FromDate { get; set; }

        /// <summary>
        /// Thời gian thực hiện đến ngày
        /// </summary>
        public DateTime? ToDate { get; set; }

        /// <summary>
        /// Ngày lập biên bản
        /// </summary>
        public DateTime? DocumentDate { get; set; }

        /// <summary>
        /// Địa điểm lập biên bản
        /// </summary>
        public string? Location { get; set; }

        /// <summary>
        /// Ghi chú
        /// </summary>
        public string? Note { get; set; }

        public List<AcceptanceDetail> Details { get; set; }

        public AcceptanceViewModel()
        {
            Details = new List<AcceptanceDetail>();
        }
    }
}
