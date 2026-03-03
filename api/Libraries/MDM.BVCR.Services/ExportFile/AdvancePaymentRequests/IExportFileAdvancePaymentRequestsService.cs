using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MDM.BVCR.Services.ExportFile.AdvancePaymentRequests
{
    public interface IExportFileAdvancePaymentRequestsService
    {
        public Task<byte[]> ExportAdvancePaymentRequest(Guid id, Guid monitorId, Guid fileWordId);
    }
}
