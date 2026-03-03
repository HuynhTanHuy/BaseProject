namespace MDM.BVCR.Domain.PostViewModels.Contracts.Acceptances
{
    public class PostAcceptanceViewModel
    {

        /// <summary>
        /// Số chứng từ
        /// </summary>
        public string No { get; set; }

        /// <summary>
        /// Id hợp đồng
        /// </summary>
        public Guid ContractId { get; set; }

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
        public string Location { get; set; }

        /// <summary>
        /// Ghi chú
        /// </summary>
        public string Note { get; set; }

        public List<PostAcceptanceDetailToSaveViewModel> AcceptanceDetails { get; set; }

        public PostAcceptanceViewModel()
        {
            AcceptanceDetails = new List<PostAcceptanceDetailToSaveViewModel>();
        }
    }        
}
