using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MDM.BVCR.Services.ExportFile.RepairsNotes
{
    public interface IExportFileRepairsNotesService
    {
        public Task<byte[]> ExportRepairNote(Guid id, Guid monitorId, Guid fileWordId);
    }
}
