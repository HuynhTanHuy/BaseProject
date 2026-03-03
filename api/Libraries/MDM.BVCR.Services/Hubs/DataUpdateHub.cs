using Microsoft.AspNetCore.SignalR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MDM.BVCR.Services.Hubs
{
    public class DataUpdateHub : Hub
    {
        // Gửi thông báo cập nhật data cho tất cả client
        public async Task BroadcastDataChanged(string listKey, string action, object data)
        {
            // action = create | update | delete
            try
            {
                await Clients.All.SendAsync("DataChanged", new { listKey, action, data });
            }
            catch (Exception ex)
            {
                Console.WriteLine("BroadcastDataChanged error: " + ex);
                throw;
            }
        }
    }
}
