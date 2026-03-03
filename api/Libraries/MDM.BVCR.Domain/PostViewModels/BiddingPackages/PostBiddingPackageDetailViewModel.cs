using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MDM.BVCR.Domain.PostViewModels.BiddingPackages
{
    public class PostBiddingPackageDetailViewModel
    {
      
        /// <summary>
        /// Gói thầu
        /// </summary>

        public Guid? EquipmentGroupId { get; set; }

        /// <summary>
        /// Id nhóm vật tư không tiêu hao
        /// </summary>
        public Guid? MaterialGroupId { get; set; }

        /// <summary>
        /// Id nhóm vật tư tiêu hao
        /// </summary>
        public Guid? ConsumableMaterialGroupId { get; set; }

        /// <summary>
        /// Id nhóm dịch vụ
        /// </summary>
        public Guid? ExpenseGroupId { get; set; }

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

        ///// <summary>
        ///// Số hóa đơn
        ///// </summary>
        //public string InvoiceNumber { get; set; }
        ///// <summary>
        ///// Ngày hóa đơn
        ///// </summary>
        //public DateTime? InvoiceDate { get; set; }

        /// <summary>
        /// Mô tả kỹ thuật
        /// </summary>
        public string TechnicalDescription { get; set; }

        /// <summary>
        /// Id dự trù vật tư
        /// </summary>
        public Guid? PlanningMaterialId { get; set; }
    }
}
