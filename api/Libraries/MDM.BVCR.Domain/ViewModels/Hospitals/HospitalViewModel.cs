namespace MDM.BVCR.Domain.ViewModels.Hospitals
{
    /// <summary>
    /// View model Bệnh viện
    /// </summary>
    public class HospitalViewModel : ViewModelEntity
    {
        /// <summary>
        /// Mã BHYT
        /// </summary>
        public string CodeBHYT { get; set; }

        /// <summary>
        /// Mã quan hệ ngân sách
        /// </summary>
        public string CodeQHNS { get; set; }

        /// <summary>
        /// Mã bệnh viện
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// Tên bệnh viện
        /// </summary>
        public string Name { get; set; }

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
        /// Tên lãnh đạo
        /// </summary>
        public string Leader { get; set; }

        /// <summary>
        /// Ghi chú
        /// </summary>
        public string Note { get; set; }

        /// <summary>
        /// Trực thuộc
        /// </summary>
        public string GovernedBy { get; set; }

        /// <summary>
        /// Tên viết tắt
        /// </summary>
        public string Abbreviation { get; set; }

        /// <summary>
        /// Nơi ký
        /// </summary>
        public string SigningPlace { get; set; }
        public string Website { get; set; }
        public string TaxCode { get; set; }
        public string BankAccount { get; set; }
    }
}
