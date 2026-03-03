using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MDM.BVCR.Services.ExportFile.Acceptances
{
    public interface IExportFileAcceptancesService
    {
        public Task<byte[]> ExportAcceptance(Guid id, Guid monitorId, Guid fileWordId);
    }
}
