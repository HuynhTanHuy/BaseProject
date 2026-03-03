using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MDM.BVCR.Domain.ViewModels.Contracts
{
    public class ContractbyIdViewModel: ContractViewModel
    {
        public List<ContractSupplierViewModel> Suppliers { get; set; }
        public List<ContractFundingViewModel> Fundings { get; set; }
        public List<ContractDetailViewModel> Details { get; set; }
        // Tổng tiền đã đề nghị thanh toán
        public decimal TotalRequestedPaymentAmount { get; set; }
        // Tổng tiền thực thanh toán
        public decimal TotalActualPaymentAmount { get; set; }
        // Tổng tiền tạm ứng
        public decimal TotalAdvanceAmount { get; set; }
        // Tổng tiền đã cấn trừ tạm ứng
        public decimal TotalAdvanceDeductedAmount { get; set; }
    }
}
