using Microsoft.AspNetCore.SignalR;
using System;
using System.Threading.Tasks;

namespace DBSales.Hubs
{
    public class DataSyncHub : Hub
    {
        private readonly ILogger<DataSyncHub> _logger;

        public DataSyncHub(ILogger<DataSyncHub> logger)
        {
            _logger = logger;
        }

        public override async Task OnConnectedAsync()
        {
            var connectionId = Context.ConnectionId;
            var userAgent = Context.GetHttpContext()?.Request.Headers["User-Agent"].ToString();

            _logger.LogInformation("========================================");
            _logger.LogInformation("📡 NEW CLIENT CONNECTED");
            _logger.LogInformation($"🆔 Connection ID: {connectionId}");
            _logger.LogInformation($"🌐 User Agent: {userAgent}");
            _logger.LogInformation($"⏰ Time: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            _logger.LogInformation("========================================");

            await Clients.Caller.SendAsync("Connected", new
            {
                connectionId = connectionId,
                message = "Successfully connected to SignalR",
                timestamp = DateTime.Now
            });

            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var connectionId = Context.ConnectionId;

            _logger.LogInformation("========================================");
            _logger.LogInformation("📡 CLIENT DISCONNECTED");
            _logger.LogInformation($"🆔 Connection ID: {connectionId}");
            _logger.LogInformation($"⏰ Time: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");

            if (exception != null)
                _logger.LogError(exception, "❌ Disconnection with error");

            _logger.LogInformation("========================================");

            await base.OnDisconnectedAsync(exception);
        }

        public async Task NotifySyncProgress(object progress)
        {
            _logger.LogInformation("📊 Sending sync progress notification");
            await Clients.All.SendAsync("SyncProgress", progress);
        }

        public async Task NotifySyncCompleted(object result)
        {
            _logger.LogInformation("✅ Sending sync completed notification");
            await Clients.All.SendAsync("SyncCompleted", result);
        }

        public async Task NotifySyncFailed(object error)
        {
            _logger.LogError("❌ Sending sync failed notification");
            await Clients.All.SendAsync("SyncFailed", error);
        }

        public async Task Ping()
        {
            _logger.LogInformation($"🏓 Ping received from {Context.ConnectionId}");
            await Clients.Caller.SendAsync("Pong", new
            {
                message = "Pong",
                timestamp = DateTime.Now
            });
        }
    }
}