using MDM.BVCR.Services.Hubs;
using Microsoft.AspNetCore.SignalR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Collections.Specialized.BitVector32;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace MDM.BVCR.Services.DataUpdate
{
    public class DataUpdateService : IDataUpdateService
    {
        private readonly IHubContext<DataUpdateHub> _hubContext;

        public DataUpdateService(IHubContext<DataUpdateHub> hubContext)
        {
            _hubContext = hubContext;
        }

        public async Task BroadcastDataChangedAsync(string listKey, string action, object data)
        {
            try
            {
                await _hubContext.Clients.All.SendAsync("DataChanged", new { listKey, action, data });
            }
            catch (Exception ex)
            {
                Console.WriteLine("BroadcastDataChanged error: " + ex);
                throw;
            }
        }

    }
}
