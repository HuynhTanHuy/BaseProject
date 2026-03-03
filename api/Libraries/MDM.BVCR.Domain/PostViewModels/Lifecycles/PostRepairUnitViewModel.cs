namespace MDM.BVCR.Domain.PostViewModels.Lifecycles
{
    public class PostRepairUnitViewModel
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
        /// Id đối tác
        /// </summary>
        public Guid CurrentUnitId { get; set; }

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
}
