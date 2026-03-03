namespace MDM.BVCR.Domain.ViewModels.Lifecycles
{
    public class InspectionUnitViewModel : ViewModelEntityUser
    {
        /// <summary>
        /// Id đơn vị kiểm định trước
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
        /// Đối tác
        /// </summary>
        public string CurrentUnitCode { get; set; }

        /// <summary>
        /// Đối tác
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
        /// Hiệu lực
        /// </summary>
        public bool IsValidity { get; set; }

        public bool IsUsing { get; set; }
    }
}
