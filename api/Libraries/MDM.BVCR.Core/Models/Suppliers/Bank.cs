using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace MDM.BVCR.Core.Models.Suppliers
{
   
    public class Bank : AuditedEntity
    {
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
        /// Mã SWIFT của ngân hàng
        /// </summary>
        public string Swift { get; set; }

        /// <summary>
        /// Website của ngân hàng
        /// </summary>
        public string Website { get; set; }

        /// <summary>
        /// Ngày thành lập ngân hàng
        /// </summary>
        public DateTime? EstDate { get; set; }

        /// <summary>
        /// Vốn điều lệ của ngân hàng
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal CharterCapital { get; set; }

        /// <summary>
        /// Trụ sở chính của ngân hàng
        /// </summary>
        public string HeadOffice { get; set; }

        /// <summary>
        /// Giấy phép hoạt động của ngân hàng
        /// </summary>
        public string License { get; set; }

        /// <summary>
        /// Logo của ngân hàng
        /// </summary>
        public string Logo { get; set; }

        /// <summary>
        /// Trạng thái sử dụng của ngân hàng
        /// </summary>
        public bool IsUsing { get; set; }

        public Bank()
        {
            IsUsing = true;
        }
    }
}
