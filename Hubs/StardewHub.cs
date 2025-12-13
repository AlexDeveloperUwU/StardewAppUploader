using Microsoft.AspNetCore.SignalR;
using StardewUploader.Services;

namespace StardewUploader.Hubs
{
    public class StardewHub : Hub
    {
        private readonly StardewService _stardewService;

        public StardewHub(StardewService stardewService)
        {
            _stardewService = stardewService;
        }

        public override async Task OnConnectedAsync()
        {
            Console.WriteLine(
                $"[Hub] Client connected: {Context.ConnectionId}. Syncing latest save..."
            );

            await _stardewService.PushLatestSaveToClient(Context.ConnectionId);

            await base.OnConnectedAsync();
        }
    }
}