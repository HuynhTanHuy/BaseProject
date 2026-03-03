using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MDM.BVCR.Domain.ViewModels.Patients
{
    public class PatientAssignedViewModel : ViewModelEntity
    {
        /// <summary>
        /// Thời gian điều trị
        /// </summary>
        public DateTime TreatmentTime { get; set; }

        /// <summary>
        /// Id bệnh nhân
        /// </summary>
        public Guid PatienId { get; set; }

        /// <summary>
        /// Thời gian yêu cầu
        /// </summary>
        public DateTime RequestTime { get; set; }

        /// <summary>
        /// Thời gian thực hiện
        /// </summary>
        public DateTime ExecutionTime { get; set; }

        /// <summary>
        /// Mã bệnh nhân
        /// </summary>
        public string PatientCode { get; set; }

        /// <summary>
        /// Mã nhập viện
        /// </summary>
        public string AdmissionCode { get; set; }

        /// <summary>
        /// Họ tên bệnh nhân
        /// </summary>
        public string PatientFullName { get; set; }

        /// <summary>
        /// Mã y tế
        /// </summary>
        public string MedicalCode { get; set; }

        /// <summary>
        /// Giới tính
        /// </summary>
        public string Gender { get; set; }

        /// <summary>
        /// Năm sinh
        /// </summary>
        public string BirthYear { get; set; }

        /// <summary>
        /// Số thẻ BHYT
        /// </summary>
        public string HealthInsuranceNumber { get; set; }

        /// <summary>
        /// Mã giường bệnh
        /// </summary>
        public string BedCode { get; set; }

        /// <summary>
        /// Id đối tượng
        /// </summary>
        public Guid PatientTypeId { get; set; }

        public List<ServiceGroupsViewModel> ServiceGroups { get; set; }

    }

    public class ServiceGroupsViewModel : ViewModelEntity
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public List<ServiceDetailViewModel> Services { get; set; }
    }
    public class ServiceDetailViewModel : ViewModelEntity
    {
        public string Code { get; set; }
        public string Name { get; set; }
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
        public List<ServiceMapEquipmentViewModel> Equipments { get; set; }
    }
    public class ServiceMapEquipmentViewModel : ViewModelEntityId
    {
        /// <summary>
        /// Id dịch vụ được bệnh nhân sử dụng
        /// </summary>
        public Guid PatientAssignedServiceId { get; set; }

        /// <summary>
        ///  Id thiết bị
        /// </summary>
        public Guid EquipmentId { get; set; }
        public string EquipmentCode { get; set; }
        public string EquipmentName { get; set; }

        /// <summary>
        /// Id người thêm
        /// </summary>
        public Guid CreatorId { get; set; }

        /// <summary>
        /// Thời gian thêm
        /// </summary>
        public DateTime CreateDate { get; set; }
    }
}
