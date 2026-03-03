namespace MDM.BVCR.Domain.ViewModels.Lifecycles
{
    public class RepairUnitViewModel : ViewModelEntityUser
    {
        /// <summary>
        /// Id đơn vị bảo hành trước
        /// </summary>
        public Guid? PreviousUnitId { get; set; }

        /// <summary>
        /// Id thiết bị
        /// </summary>
        public Guid EquipmentId { get; set; }

        /// <summary>
        /// Tên thiết bị
        /// </summary>
        public string EquipmentName { get; set; }

        /// <summary>
        /// Mã thiết bị
        /// </summary>
        public string EquipmentCode { get; set; }

        /// <summary>
        /// Id đối tác
        /// </summary>
        public Guid CurrentUnitId { get; set; }

        /// <summary>
        /// Tên đối tác
        /// </summary>
        public string CurrentUnitName { get; set; }

        /// <summary>
        /// Ghi chú
        /// </summary>
        public string Note { get; set; }

        /// <summary>
        /// Ngày kí
        /// </summary>
        public DateTime? SigningDate { get; set; }

        /// <summary>
        /// Số hợp đồng
        /// </summary>
        public string Number { get; set; }

        /// <summary>
        /// Từ ngày
        /// </summary>
        public DateTime From { get; set; }

        /// <summary>
        /// Đến ngày
        /// </summary>
        public DateTime To { get; set; }

        /// <summary>
        /// Bao gồm linh kiện thay thế
        /// </summary>
        public bool IsIncludeReplacementParts { get; set; }

        /// <summary>
        /// Bao gồm linh kiện thay thế từ ngày
        /// </summary>
        public DateTime? IncludeReplacementPartsFrom { get; set; }

        /// <summary>
        /// Bao gồm linh kiện thay thế đến ngày
        /// </summary>
        public DateTime? IncludeReplacementPartsTo { get; set; }

        /// <summary>
        /// Hiệu lực
        /// </summary>
        public bool IsValidity { get; set; }

        public bool IsUsing { get; set; }
    }
    public class RepairUnitInfoViewModel : ViewModelEntityUser
    {

        /// <summary>
        /// Id thiết bị
        /// </summary>
        public Guid EquipmentId { get; set; }

        /// <summary>
        /// Tên thiết bị
        /// </summary>
        public string EquipmentName { get; set; }

        /// <summary>
        /// Mã thiết bị
        /// </summary>
        public string EquipmentCode { get; set; }

        /// <summary>
        /// Ghi chú
        /// </summary>
        public string Note { get; set; }

        /// <summary>
        /// Bao gồm linh kiện thay thế
        /// </summary>
        public bool IsIncludeReplacementParts { get; set; }

        /// <summary>
        /// Bao gồm linh kiện thay thế từ ngày
        /// </summary>
        public DateTime? IncludeReplacementPartsFrom { get; set; }

        /// <summary>
        /// Bao gồm linh kiện thay thế đến ngày
        /// </summary>
        public DateTime? IncludeReplacementPartsTo { get; set; }

        /// <summary>
        /// Hiệu lực
        /// </summary>
        public bool IsValidity { get; set; }

        public bool IsUsing { get; set; }
        /// <summary>
        /// Mã đối tác
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// Tên đầy đủ
        /// </summary>
        public string Name { get; set; }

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
    }
}
