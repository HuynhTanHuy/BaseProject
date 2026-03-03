namespace MDM.BVCR.Domain.PostViewModels.Patients
{
    public class PostPatientAssignedServiceViewModel
    {
        /// <summary>
        /// Thời gian điều trị
        /// </summary>
        public DateTime TreatmentTime { get; set; }

        /// <summary>
        /// Id dịch vụ
        /// </summary>
        public Guid ServiceId { get; set; }

        /// <summary>
        /// Mã loại giá
        /// </summary>
        public string PriceTypeCode { get; set; }

        /// <summary>
        /// Tên loại giá
        /// </summary>
        public string PriceTypeName { get; set; }

        /// <summary>
        /// Mã nơi thực hiện
        /// </summary>
        public string LocationCode { get; set; }

        /// <summary>
        /// Tên nơi thực hiện
        /// </summary>
        public string LocationName { get; set; }

        /// <summary>
        /// Mã loại phẫu thuật
        /// </summary>
        public string SurgeryTypeCode { get; set; }

        /// <summary>
        /// Tên loại phẫu thuật
        /// </summary>
        public string SurgeryTypeName { get; set; }

        /// <summary>
        /// Số lượng
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// Đơn giá
        /// </summary>
        public decimal UnitPrice { get; set; }

        /// <summary>
        /// Thành tiền
        /// </summary>
        public decimal TotalAmount { get; set; }

        /// <summary>
        /// Đơn giá bảo hiểm y tế
        /// </summary>
        public decimal UnitPriceHI { get; set; }

        /// <summary>
        /// Bảo hiểm thanh toán
        /// </summary>
        public decimal InsurancePaid { get; set; }

        /// <summary>
        /// Bệnh nhân thanh toán
        /// </summary>
        public decimal PatientPaid { get; set; }

        /// <summary>
        /// Thời gian yêu cầu
        /// </summary>
        public DateTime RequestTime { get; set; }

        /// <summary>
        /// Thời gian thực hiện
        /// </summary>
        public DateTime ExecutionTime { get; set; }

        /// <summary>
        /// Thiết bị được bệnh nhân sử dụng
        /// </summary>
        public List<PostPatientServiceEquipmentViewModel> Equipments { get; set; }
    }
}
