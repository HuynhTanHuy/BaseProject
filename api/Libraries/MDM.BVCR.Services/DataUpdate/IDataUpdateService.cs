using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MDM.BVCR.Services.DataUpdate
{
    public interface IDataUpdateService
    {
        Task BroadcastDataChangedAsync(string listKey, string action, object data);
    }
}
