using System;

namespace MDM.BVCR.Core.Models.Suppliers.ViewModels
{
    public class BankViewModel
    {
        /// <summary>
        /// Id ngân hàng
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Mã ngân hàng
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// Tên ngân hàng
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Tên ngân hàng bằng tiếng Anh
        /// </summary>
        public string EngName { get; set; }

        /// <summary>
        /// Loại ngân hàng
        /// </summary>
        public string Type { get; set; }

        /// <summary>
        /// Mã SWIFT
        /// </summary>
        public string Swift { get; set; }

        /// <summary>
        /// Website ngân hàng
        /// </summary>
        public string Website { get; set; }

        /// <summary>
        /// Ngày thành lập
        /// </summary>
        public DateTime? EstDate { get; set; }

        /// <summary>
        /// Vốn điều lệ
        /// </summary>
        public decimal CharterCapital { get; set; }

        /// <summary>
        /// Trụ sở chính
        /// </summary>
        public string HeadOffice { get; set; }

        /// <summary>
        /// Giấy phép hoạt động
        /// </summary>
        public string License { get; set; }

        /// <summary>
        /// Logo
        /// </summary>
        public string Logo { get; set; }

        /// <summary>
        /// Trạng thái sử dụng
        /// </summary>
        public bool IsUsing { get; set; }
    }
}
