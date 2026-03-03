using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MDM.BVCR.Services.ExportFile.PaymentRequests
{
    public interface IExportFilePaymentRequestsService
    {
        public Task<byte[]> ExportPaymentRequest(Guid id, Guid monitorId, Guid fileWordId);
    }
}
