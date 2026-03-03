using System.ComponentModel.DataAnnotations.Schema;

namespace MDM.BVCR.Core.Models.Patients
{
    /// <summary>
    /// Bệnh nhân sử dụng dịch vụ
    /// </summary>
    public class PatientAssignedService : AuditedEntity
    {
        /// <summary>
        /// Thời gian điều trị
        /// </summary>
        public DateTime TreatmentTime { get; set; }

        /// <summary>
        /// Id bệnh nhân
        /// </summary>
        public Guid PatienId { get; set; }
        public virtual Patient Patient { get; set; }
        /// <summary>
        /// Id dịch vụ
        /// </summary>
        public Guid ServiceId { get; set; }
        public virtual Service Service { get; set; }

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
        [Column(TypeName = "decimal(11,0)")]
        public decimal UnitPrice { get; set; }

        /// <summary>
        /// Thành tiền
        /// </summary>
        [Column(TypeName = "decimal(11,0)")]
        public decimal TotalAmount { get; set; }

        /// <summary>
        /// Đơn giá bảo hiểm y tế
        /// </summary>
        [Column(TypeName = "decimal(11,0)")]
        public decimal UnitPriceHI { get; set; }

        /// <summary>
        /// Bảo hiểm thanh toán
        /// </summary>
        [Column(TypeName = "decimal(11,0)")]
        public decimal InsurancePaid { get; set; }

        /// <summary>
        /// Bệnh nhân thanh toán
        /// </summary>
        [Column(TypeName = "decimal(11,0)")]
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
        /// Danh sách thiết bị
        /// </summary>
        public virtual ICollection<PatientServiceEquipment> Equipments { get; set; }
    }
}
