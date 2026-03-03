using MDM.BVCR.Domain.ViewModels.Equipments;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MDM.BVCR.Domain.ViewModels.BiddingPackages
{
    public class BiddingPackageDetailViewModel : ViewModelEntityUser
    {
        public Guid? BiddingPackageId { get; set; }
        
        /// <summary>
        /// Tên gói thầu
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Tên dự toán
        /// </summary>
        public string EstimateName { get; set; }

        /// <summary>
        /// Người chấp nhận
        /// </summary>
        public string Approver { get; set; }

        /// <summary>
        /// Ghi chú
        /// </summary>
        public string Note { get; set; }

        /// <summary>
        /// Số quyết định
        /// </summary>
        public string DecisionNumber { get; set; }

        /// <summary>
        /// Số hợp đồng
        /// </summary>
        public string ContractNumber { get; set; }
        /// <summary>
        /// Ngày quyết định
        /// </summary>
        public DateTime? DecisionDate { get; set; }
        /// <summary>
        /// Ngày hợp đồng
        /// </summary>
        public DateTime? ContractDate { get; set; }
        /// <summary>
        /// Nhóm thiết bị
        /// </summary>
        public Guid? EquipmentGroupId { get; set; }
        public string EquipmentGroupCode { get; set; }
        public string EquipmentGroupName { get; set; }

        /// <summary>
        /// Id nhóm vật tư không tiêu hao
        /// </summary>
        public Guid? MaterialGroupId { get; set; }
        public string MaterialGroupCode { get; set; }
        public string MaterialGroupName { get; set; }

        /// <summary>
        /// Id nhóm vật tư tiêu hao
        /// </summary>
        public Guid? ConsumableMaterialGroupId { get; set; }
        public string ConsumableMaterialGroupCode { get; set; }
        public string ConsumableMaterialGroupName { get; set; }

        /// <summary>
        /// Id nhóm dịch vụ
        /// </summary>
        public Guid? ExpenseGroupId { get; set; }
        public string ExpenseGroupCode { get; set; }
        public string ExpenseGroupName { get; set; }

        /// <summary>
        /// Số lượng
        /// </summary>
        public int Quantity { get; set; }

       

        /// <summary>
        /// Nhãn hiệu
        /// </summary>
        public string Brand { get; set; }

        /// <summary>
        /// Hãng sản xuất
        /// </summary>
        public string Manufacturer { get; set; }

        /// <summary>
        /// Xuất xứ
        /// </summary>
        public string Origin { get; set; }

        /// <summary>
        /// Số hóa đơn
        /// </summary>
        public string InvoiceNumber { get; set; }
        /// <summary>
        /// Ngày hóa đơn
        /// </summary>
        public DateTime? InvoiceDate { get; set; }

        /// <summary>
        /// Mô tả kỹ thuật
        /// </summary>
        public string TechnicalDescription { get; set; }

        /// <summary>
        /// Thiết bị
        /// </summary>
        //public List<EquipmentViewModel> Equipments { get; set; }
        public int CountEquipments { get; set; }

        /// <summary>
        /// Id dự trù vật tư
        /// </summary>
        public Guid? PlanningMaterialId { get; set; }

        /// <summary>
        /// Tên vật tư
        /// </summary>
        public string MaterialName { get; set; }
        public bool IsContractDetail { get; set; }

    }
}
