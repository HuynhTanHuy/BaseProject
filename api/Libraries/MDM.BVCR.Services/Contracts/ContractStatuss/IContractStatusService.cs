using MDM.BVCR.Domain.ViewModels.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MDM.BVCR.Services.Contracts.ContractStatus
{
    public interface IContractStatusService
    {
        public Task<IQueryable<ContractStatusViewModel>> GetAll();
    }
}
