using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MDM.BVCR.Services.ExportFile.LiquidationContracts
{
    public interface IExportFileLiquidationContractsService
    {
        public Task<byte[]> ExportLiquidationContract(Guid id, Guid monitorId, Guid fileWordId);
    }
}
