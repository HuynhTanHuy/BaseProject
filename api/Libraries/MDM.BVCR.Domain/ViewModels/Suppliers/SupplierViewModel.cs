namespace MDM.BVCR.Domain.ViewModels.Suppliers
{
    public class SupplierViewModel : ViewModelEntityNotDelete
    {
        /// <summary>
        /// Mã đối tác
        /// </summary>
        public string Code { get; set; }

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
        /// Số điện thoại người liên hệ chính
        /// </summary>
        public string ContactPhone { get; set; }

        /// <summary>
        /// Mã số thuế
        /// </summary>
        public string TaxCode { get; set; }

        /// <summary>
        /// Id khu vực
        /// </summary>
        public Guid? PlaceId { get; set; }

        /// <summary>
        /// Tên phường/xã
        /// </summary>
        public string WardName { get; set; }

        /// <summary>
        /// Tên quận/huyện
        /// </summary>
        public string DistrictName { get; set; }

        /// <summary>
        /// Tên tỉnh/thành phố
        /// </summary>
        public string ProvinceName { get; set; }

        public DateTime? From { get; set; }

        public DateTime? To { get; set; }

        public bool IsUsing { get; set; }
        public Guid? SupplierLegalId { get; set; }
    }
}
