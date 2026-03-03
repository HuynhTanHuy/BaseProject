using Microsoft.AspNetCore.SignalR;

namespace MDM.BVCR.Services.Hubs;

public class NotificationHub : Hub
{
    public override async Task OnConnectedAsync()
    {
        var userId = Context.GetHttpContext()?.Request.Query["userId"];
        if (!string.IsNullOrEmpty(userId))
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, userId);
        }
        await base.OnConnectedAsync();
    }

    // Gửi tin nhắn riêng cho 1 user
    public async Task SendPrivateMessage(string userId, string message)
    {
        await Clients.Group(userId).SendAsync("ReceiveMessage", message);
    }
}