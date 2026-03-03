namespace MDM.BVCR.Domain.PostViewModels.Suppliers
{
    public class PostSupplierViewModel
    {

        /// <summary>
        /// Tên đầy đủ
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Tên người đại điện
        /// </summary>
        public string Representative { get; set; }

        /// <summary>
        /// Chức vụ người đại diện
        /// </summary>
        public string Position { get; set; }

        /// <summary>
        /// Tên viết tắt
        /// </summary>
        public string Abbreviation { get; set; }

        /// <summary>
        /// Địa chỉ
        /// </summary>
        public string Address { get; set; }

        /// <summary>
        /// Số điện thoại
        /// </summary>
        public string Phone { get; set; }

        /// <summary>
        /// Email
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// Người liên hệ chính
        /// </summary>
        public string ContactPerson { get; set; }

        /// <summary>
        /// Số điện thoại liên hệ
        /// </summary>
        public string ContactPhone { get; set; }
        /// <summary>
        /// Id khu vực
        /// </summary>
        public Guid? PlaceId { get; set; }

        /// <summary>
        /// Id pháp lý
        /// </summary>
        public Guid? SupplierLegalId { get; set; }

        public DateTime? From { get; set; }

        public DateTime? To { get; set; }

        public bool IsUsing { get; set; }
    }
}
