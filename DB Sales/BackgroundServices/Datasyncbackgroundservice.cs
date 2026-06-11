#region bACKGROUND SERVICES BASIC
//using Microsoft.AspNetCore.SignalR;
//using Microsoft.Extensions.DependencyInjection;
//using Microsoft.Extensions.Hosting;
//using Microsoft.Extensions.Logging;
//using Microsoft.Extensions.Configuration;
//using System;
//using System.Threading;
//using System.Threading.Tasks;
//using DBSales.Hubs;
//using DBSales.Services;
//namespace DBSales.BackgroundServices
//{
//    public class DataSyncBackgroundService : BackgroundService
//    {
//        private readonly IServiceProvider _serviceProvider;
//        private readonly ILogger<DataSyncBackgroundService> _logger;
//        private readonly IConfiguration _configuration;
//        private readonly IHubContext<DataSyncHub> _hubContext;

//        public DataSyncBackgroundService(
//            IServiceProvider serviceProvider,
//            ILogger<DataSyncBackgroundService> logger,
//            IConfiguration configuration,
//            IHubContext<DataSyncHub> hubContext)
//        {
//            _serviceProvider = serviceProvider;
//            _logger = logger;
//            _configuration = configuration;
//            _hubContext = hubContext;
//        }


//        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
//        {
//            var enabled = _configuration.GetValue<bool>("BackgroundService:Enabled", true);

//            if (!enabled)
//            {
//                _logger.LogInformation("🔴 Background sync service is DISABLED");
//                return;
//            }

//            _logger.LogInformation("========================================");
//            _logger.LogInformation("🟢 Background Sync Service STARTED");
//            _logger.LogInformation("========================================");

//            var initialDelayMinutes = _configuration.GetValue<int>("BackgroundService:InitialDelayMinutes", 1);
//            var syncIntervalMinutes = _configuration.GetValue<int>("BackgroundService:SyncIntervalMinutes", 10);

//            _logger.LogInformation($"⏰ Initial delay: {initialDelayMinutes} minute(s)");
//            _logger.LogInformation($"🔄 Sync interval: {syncIntervalMinutes} minute(s)");
//            _logger.LogInformation("========================================");

//            // Initial delay
//            await Task.Delay(TimeSpan.FromMinutes(initialDelayMinutes), stoppingToken);

//            while (!stoppingToken.IsCancellationRequested)
//            {
//                var syncStartTime = DateTime.Now;

//                try
//                {
//                    _logger.LogInformation("========================================");
//                    _logger.LogInformation($"🔄 Starting AUTO SYNC at {syncStartTime:yyyy-MM-dd HH:mm:ss}");
//                    _logger.LogInformation("========================================");

//                    using (var scope = _serviceProvider.CreateScope())
//                    {
//                        var odataService = scope.ServiceProvider.GetRequiredService<ODataService>();

//                        // Sync TODAY only
//                        var request = new ODataRequest
//                        {
//                            StartDate = DateTime.Today,
//                            EndDate = DateTime.Today
//                        };

//                        _logger.LogInformation($"📅 Syncing TODAY: {DateTime.Today:yyyy-MM-dd}");

//                        var result = await odataService.FetchAndSaveDataAsync(request);

//                        var syncEndTime = DateTime.Now;
//                        var duration = (syncEndTime - syncStartTime).TotalSeconds;

//                        if (result.Success)
//                        {
//                            _logger.LogInformation("========================================");
//                            _logger.LogInformation($"✅ AUTO-SYNC COMPLETED SUCCESSFULLY");
//                            _logger.LogInformation($"📊 Total Records: {result.TotalRecords}");
//                            _logger.LogInformation($"📦 Batch ID: {result.BatchId}");
//                            _logger.LogInformation($"⏱️  Duration: {duration:F2} seconds");
//                            _logger.LogInformation("========================================");

//                            // ✅ إرسال إشعار النجاح لكل العملاء
//                            var notification = new
//                            {
//                                success = true,
//                                totalRecords = result.TotalRecords,
//                                batchId = result.BatchId,
//                                syncTime = syncEndTime.ToString("yyyy-MM-dd HH:mm:ss"),
//                                duration = Math.Round(duration, 2),
//                                message = $"Sync completed: {result.TotalRecords} records"
//                            };

//                            await _hubContext.Clients.All.SendAsync("SyncCompleted", notification, stoppingToken);

//                            _logger.LogInformation("📡 SignalR notification sent to all clients");
//                        }
//                        else
//                        {
//                            _logger.LogError("========================================");
//                            _logger.LogError($"❌ AUTO-SYNC FAILED");
//                            _logger.LogError($"Error: {result.ErrorMessage}");
//                            _logger.LogError($"⏱️  Duration: {duration:F2} seconds");
//                            _logger.LogError("========================================");

//                            // ✅ إرسال إشعار الفشل
//                            var errorNotification = new
//                            {
//                                success = false,
//                                error = result.ErrorMessage,
//                                syncTime = syncEndTime.ToString("yyyy-MM-dd HH:mm:ss"),
//                                duration = Math.Round(duration, 2),
//                                message = "Sync failed"
//                            };

//                            await _hubContext.Clients.All.SendAsync("SyncFailed", errorNotification, stoppingToken);

//                            _logger.LogInformation("📡 SignalR error notification sent to all clients");
//                        }
//                    }

//                    _logger.LogInformation($"⏰ Next sync in {syncIntervalMinutes} minute(s)");
//                }
//                catch (Exception ex)
//                {
//                    var syncEndTime = DateTime.Now;
//                    var duration = (syncEndTime - syncStartTime).TotalSeconds;

//                    _logger.LogError("========================================");
//                    _logger.LogError(ex, "❌ CRITICAL ERROR in background sync");
//                    _logger.LogError($"⏱️  Duration: {duration:F2} seconds");
//                    _logger.LogError("========================================");

//                    try
//                    {
//                        // ✅ إرسال إشعار بالخطأ الحرج
//                        var criticalError = new
//                        {
//                            success = false,
//                            error = ex.Message,
//                            syncTime = syncEndTime.ToString("yyyy-MM-dd HH:mm:ss"),
//                            duration = Math.Round(duration, 2),
//                            message = "Critical sync error"
//                        };

//                        await _hubContext.Clients.All.SendAsync("SyncFailed", criticalError, stoppingToken);

//                        _logger.LogInformation("📡 SignalR critical error notification sent");
//                    }
//                    catch (Exception hubEx)
//                    {
//                        _logger.LogError(hubEx, "❌ Error sending SignalR notification");
//                    }
//                }

//                // Wait for next interval
//                await Task.Delay(TimeSpan.FromMinutes(syncIntervalMinutes), stoppingToken);
//            }

//            _logger.LogInformation("========================================");
//            _logger.LogInformation("🔴 Background Sync Service STOPPED");
//            _logger.LogInformation("========================================");
//        }
//    }
//} 
#endregion

//using Microsoft.AspNetCore.SignalR;
//using Microsoft.Extensions.DependencyInjection;
//using Microsoft.Extensions.Hosting;
//using Microsoft.Extensions.Logging;
//using Microsoft.Extensions.Configuration;
//using System;
//using System.Threading;
//using System.Threading.Tasks;
//using DBSales.Hubs;
//using DBSales.Services;

//namespace DBSales.BackgroundServices
//{
//    public class DataSyncBackgroundService : BackgroundService
//    {
//        private readonly IServiceProvider _serviceProvider;
//        private readonly ILogger<DataSyncBackgroundService> _logger;
//        private readonly IConfiguration _configuration;
//        private readonly IHubContext<DataSyncHub> _hubContext;

//        public DataSyncBackgroundService(
//            IServiceProvider serviceProvider,
//            ILogger<DataSyncBackgroundService> logger,
//            IConfiguration configuration,
//            IHubContext<DataSyncHub> hubContext)
//        {
//            _serviceProvider = serviceProvider;
//            _logger = logger;
//            _configuration = configuration;
//            _hubContext = hubContext;
//        }

//        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
//        {
//            var enabled = _configuration.GetValue<bool>("BackgroundService:Enabled", true);

//            if (!enabled)
//            {
//                _logger.LogInformation("🔴 Background sync service is DISABLED");
//                return;
//            }

//            _logger.LogInformation("========================================");
//            _logger.LogInformation("🟢 Background Sync Service STARTED");
//            _logger.LogInformation("========================================");

//            var initialDelayMinutes = _configuration.GetValue<int>("BackgroundService:InitialDelayMinutes", 1);
//            var syncIntervalMinutes = _configuration.GetValue<int>("BackgroundService:SyncIntervalMinutes", 10);

//            _logger.LogInformation($"⏰ Initial delay: {initialDelayMinutes} minute(s)");
//            _logger.LogInformation($"🔄 Sync interval: {syncIntervalMinutes} minute(s)");
//            _logger.LogInformation("========================================");

//            // Initial delay
//            await Task.Delay(TimeSpan.FromMinutes(initialDelayMinutes), stoppingToken);

//            while (!stoppingToken.IsCancellationRequested)
//            {
//                var syncStartTime = DateTime.Now;

//                try
//                {
//                    _logger.LogInformation("========================================");
//                    _logger.LogInformation($"🔄 Starting AUTO SYNC at {syncStartTime:yyyy-MM-dd HH:mm:ss}");
//                    _logger.LogInformation("========================================");

//                    using (var scope = _serviceProvider.CreateScope())
//                    {
//                        var odataService = scope.ServiceProvider.GetRequiredService<ODataService>();

//                        // ✅ We still call "TODAY" request only.
//                        // ✅ ODataService will decide:
//                        //   - DAILY window: delete+insert today
//                        //   - MONTHLY window: monthly rebuild once (ignores request range)
//                        //   - STOP window: returns paused message (no work)
//                        var request = new ODataRequest
//                        {
//                            StartDate = DateTime.Today,
//                            EndDate = DateTime.Today
//                        };

//                        _logger.LogInformation($"📅 Triggering sync with TODAY request: {DateTime.Today:yyyy-MM-dd}");

//                        var result = await odataService.FetchAndSaveDataAsync(request);

//                        var syncEndTime = DateTime.Now;
//                        var duration = (syncEndTime - syncStartTime).TotalSeconds;

//                        if (result.Success)
//                        {
//                            _logger.LogInformation("========================================");
//                            _logger.LogInformation($"✅ AUTO-SYNC COMPLETED SUCCESSFULLY");
//                            _logger.LogInformation($"📊 Total Records: {result.TotalRecords}");
//                            _logger.LogInformation($"📦 Batch ID: {result.BatchId}");
//                            _logger.LogInformation($"📝 Message: {result.Message}");
//                            _logger.LogInformation($"⏱️  Duration: {duration:F2} seconds");
//                            _logger.LogInformation("========================================");

//                            var notification = new
//                            {
//                                success = true,
//                                totalRecords = result.TotalRecords,
//                                batchId = result.BatchId,
//                                syncTime = syncEndTime.ToString("yyyy-MM-dd HH:mm:ss"),
//                                duration = Math.Round(duration, 2),
//                                message = result.Message ?? $"Sync completed: {result.TotalRecords} records"
//                            };

//                            await _hubContext.Clients.All.SendAsync("SyncCompleted", notification, stoppingToken);
//                            _logger.LogInformation("📡 SignalR notification sent to all clients");
//                        }
//                        else
//                        {
//                            _logger.LogError("========================================");
//                            _logger.LogError($"❌ AUTO-SYNC FAILED");
//                            _logger.LogError($"Error: {result.ErrorMessage}");
//                            _logger.LogError($"📝 Message: {result.Message}");
//                            _logger.LogError($"⏱️  Duration: {duration:F2} seconds");
//                            _logger.LogError("========================================");

//                            var errorNotification = new
//                            {
//                                success = false,
//                                error = result.ErrorMessage,
//                                syncTime = syncEndTime.ToString("yyyy-MM-dd HH:mm:ss"),
//                                duration = Math.Round(duration, 2),
//                                message = result.Message ?? "Sync failed"
//                            };

//                            await _hubContext.Clients.All.SendAsync("SyncFailed", errorNotification, stoppingToken);
//                            _logger.LogInformation("📡 SignalR error notification sent to all clients");
//                        }
//                    }

//                    _logger.LogInformation($"⏰ Next sync in {syncIntervalMinutes} minute(s)");
//                }
//                catch (Exception ex)
//                {
//                    var syncEndTime = DateTime.Now;
//                    var duration = (syncEndTime - syncStartTime).TotalSeconds;

//                    _logger.LogError("========================================");
//                    _logger.LogError(ex, "❌ CRITICAL ERROR in background sync");
//                    _logger.LogError($"⏱️  Duration: {duration:F2} seconds");
//                    _logger.LogError("========================================");

//                    try
//                    {
//                        var criticalError = new
//                        {
//                            success = false,
//                            error = ex.Message,
//                            syncTime = syncEndTime.ToString("yyyy-MM-dd HH:mm:ss"),
//                            duration = Math.Round(duration, 2),
//                            message = "Critical sync error"
//                        };

//                        await _hubContext.Clients.All.SendAsync("SyncFailed", criticalError, stoppingToken);
//                        _logger.LogInformation("📡 SignalR critical error notification sent");
//                    }
//                    catch (Exception hubEx)
//                    {
//                        _logger.LogError(hubEx, "❌ Error sending SignalR notification");
//                    }
//                }

//                await Task.Delay(TimeSpan.FromMinutes(syncIntervalMinutes), stoppingToken);
//            }

//            _logger.LogInformation("========================================");
//            _logger.LogInformation("🔴 Background Sync Service STOPPED");
//            _logger.LogInformation("========================================");
//        }
//    }
//}

#region 21042026
//using Microsoft.AspNetCore.SignalR;
//using Microsoft.Extensions.DependencyInjection;
//using Microsoft.Extensions.Hosting;
//using Microsoft.Extensions.Logging;
//using Microsoft.Extensions.Configuration;
//using System;
//using System.Threading;
//using System.Threading.Tasks;
//using DBSales.Hubs;
//using DBSales.Services;

//namespace DBSales.BackgroundServices
//{
//    public class DataSyncBackgroundService : BackgroundService
//    {
//        private readonly IServiceProvider _serviceProvider;
//        private readonly ILogger<DataSyncBackgroundService> _logger;
//        private readonly IConfiguration _configuration;
//        private readonly IHubContext<DataSyncHub> _hubContext;

//        public DataSyncBackgroundService(
//            IServiceProvider serviceProvider,
//            ILogger<DataSyncBackgroundService> logger,
//            IConfiguration configuration,
//            IHubContext<DataSyncHub> hubContext)
//        {
//            _serviceProvider = serviceProvider;
//            _logger = logger;
//            _configuration = configuration;
//            _hubContext = hubContext;
//        }

//        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
//        {
//            var enabled = _configuration.GetValue<bool>("BackgroundService:Enabled", true);

//            if (!enabled)
//            {
//                _logger.LogInformation("🔴 Background sync service is DISABLED");
//                return;
//            }

//            _logger.LogInformation("========================================");
//            _logger.LogInformation("🟢 Background Sync Service STARTED");
//            _logger.LogInformation("========================================");

//            var initialDelayMinutes = _configuration.GetValue<int>("BackgroundService:InitialDelayMinutes", 1);
//            var syncIntervalMinutes = _configuration.GetValue<int>("BackgroundService:SyncIntervalMinutes", 10);

//            _logger.LogInformation($"⏰ Initial delay: {initialDelayMinutes} minute(s)");
//            _logger.LogInformation($"🔄 Sync interval: {syncIntervalMinutes} minute(s)");
//            _logger.LogInformation("========================================");

//            await Task.Delay(TimeSpan.FromMinutes(initialDelayMinutes), stoppingToken);

//            while (!stoppingToken.IsCancellationRequested)
//            {
//                var syncStartTime = DateTime.Now;

//                try
//                {
//                    _logger.LogInformation("========================================");
//                    _logger.LogInformation($"🔄 Starting AUTO SYNC at {syncStartTime:yyyy-MM-dd HH:mm:ss}");
//                    _logger.LogInformation("========================================");

//                    using (var scope = _serviceProvider.CreateScope())
//                    {
//                        var odataService = scope.ServiceProvider.GetRequiredService<ODataService>();

//                        var request = new ODataRequest
//                        {
//                            StartDate = DateTime.Today,
//                            EndDate = DateTime.Today
//                        };

//                        _logger.LogInformation($"📅 Triggering sync with TODAY request: {DateTime.Today:yyyy-MM-dd}");

//                        var result = await odataService.FetchAndSaveDataAsync(request);

//                        var syncEndTime = DateTime.Now;
//                        var duration = (syncEndTime - syncStartTime).TotalSeconds;

//                        if (result.Success)
//                        {
//                            _logger.LogInformation("========================================");
//                            _logger.LogInformation("✅ AUTO-SYNC COMPLETED SUCCESSFULLY");
//                            _logger.LogInformation($"📊 Total Records: {result.TotalRecords}");
//                            _logger.LogInformation($"📦 Batch ID: {result.BatchId}");
//                            _logger.LogInformation($"📝 Message: {result.Message}");
//                            _logger.LogInformation($"⏱️  Duration: {duration:F2} seconds");
//                            _logger.LogInformation("========================================");

//                            var notification = new
//                            {
//                                success = true,
//                                totalRecords = result.TotalRecords,
//                                batchId = result.BatchId,
//                                syncTime = syncEndTime.ToString("yyyy-MM-dd HH:mm:ss"),
//                                duration = Math.Round(duration, 2),
//                                message = result.Message ?? $"Sync completed: {result.TotalRecords} records"
//                            };

//                            await _hubContext.Clients.All.SendAsync("SyncCompleted", notification, stoppingToken);
//                            _logger.LogInformation("📡 SignalR notification sent to all clients");
//                        }
//                        else
//                        {
//                            _logger.LogError("========================================");
//                            _logger.LogError("❌ AUTO-SYNC FAILED");
//                            _logger.LogError($"Error: {result.ErrorMessage}");
//                            _logger.LogError($"📝 Message: {result.Message}");
//                            _logger.LogError($"⏱️  Duration: {duration:F2} seconds");
//                            _logger.LogError("========================================");

//                            var errorNotification = new
//                            {
//                                success = false,
//                                error = result.ErrorMessage,
//                                syncTime = syncEndTime.ToString("yyyy-MM-dd HH:mm:ss"),
//                                duration = Math.Round(duration, 2),
//                                message = result.Message ?? "Sync failed"
//                            };

//                            await _hubContext.Clients.All.SendAsync("SyncFailed", errorNotification, stoppingToken);
//                            _logger.LogInformation("📡 SignalR error notification sent to all clients");
//                        }
//                    }

//                    _logger.LogInformation($"⏰ Next sync in {syncIntervalMinutes} minute(s)");
//                }
//                catch (Exception ex)
//                {
//                    var syncEndTime = DateTime.Now;
//                    var duration = (syncEndTime - syncStartTime).TotalSeconds;

//                    _logger.LogError("========================================");
//                    _logger.LogError(ex, "❌ CRITICAL ERROR in background sync");
//                    _logger.LogError($"⏱️  Duration: {duration:F2} seconds");
//                    _logger.LogError("========================================");

//                    try
//                    {
//                        var criticalError = new
//                        {
//                            success = false,
//                            error = ex.Message,
//                            syncTime = syncEndTime.ToString("yyyy-MM-dd HH:mm:ss"),
//                            duration = Math.Round(duration, 2),
//                            message = "Critical sync error"
//                        };

//                        await _hubContext.Clients.All.SendAsync("SyncFailed", criticalError, stoppingToken);
//                        _logger.LogInformation("📡 SignalR critical error notification sent");
//                    }
//                    catch (Exception hubEx)
//                    {
//                        _logger.LogError(hubEx, "❌ Error sending SignalR notification");
//                    }
//                }

//                await Task.Delay(TimeSpan.FromMinutes(syncIntervalMinutes), stoppingToken);
//            }

//            _logger.LogInformation("========================================");
//            _logger.LogInformation("🔴 Background Sync Service STOPPED");
//            _logger.LogInformation("========================================");
//        }
//    }
//} 
#endregion

using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using System;
using System.Threading;
using System.Threading.Tasks;
using DBSales.Hubs;
using DBSales.Services;

namespace DBSales.BackgroundServices
{
    public class DataSyncBackgroundService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<DataSyncBackgroundService> _logger;
        private readonly IConfiguration _configuration;
        private readonly IHubContext<DataSyncHub> _hubContext;
        private readonly DashboardSnapshotService _dashboardSnapshotService;

        public DataSyncBackgroundService(
            IServiceProvider serviceProvider,
            ILogger<DataSyncBackgroundService> logger,
            IConfiguration configuration,
            IHubContext<DataSyncHub> hubContext,
            DashboardSnapshotService dashboardSnapshotService)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
            _configuration = configuration;
            _hubContext = hubContext;
            _dashboardSnapshotService = dashboardSnapshotService;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var enabled = _configuration.GetValue<bool>("BackgroundService:Enabled", true);

            if (!enabled)
            {
                _logger.LogInformation("🔴 Background sync service is DISABLED");
                return;
            }

            _logger.LogInformation("========================================");
            _logger.LogInformation("🟢 Background Sync Service STARTED");
            _logger.LogInformation("========================================");

            var initialDelayMinutes = _configuration.GetValue<int>("BackgroundService:InitialDelayMinutes", 1);
            var syncIntervalMinutes = _configuration.GetValue<int>("BackgroundService:SyncIntervalMinutes", 10);

            _logger.LogInformation($"⏰ Initial delay: {initialDelayMinutes} minute(s)");
            _logger.LogInformation($"🔄 Sync interval: {syncIntervalMinutes} minute(s)");
            _logger.LogInformation("========================================");

            await Task.Delay(TimeSpan.FromMinutes(initialDelayMinutes), stoppingToken);

            while (!stoppingToken.IsCancellationRequested)
            {
                var syncStartTime = DateTime.Now;

                try
                {
                    _logger.LogInformation("========================================");
                    _logger.LogInformation($"🔄 Starting AUTO SYNC at {syncStartTime:yyyy-MM-dd HH:mm:ss}");
                    _logger.LogInformation("========================================");

                    using (var scope = _serviceProvider.CreateScope())
                    {
                        var odataService = scope.ServiceProvider.GetRequiredService<ODataService>();

                        var request = new ODataRequest
                        {
                            StartDate = DateTime.Today,
                            EndDate = DateTime.Today
                        };

                        _logger.LogInformation($"📅 Triggering sync with TODAY request: {DateTime.Today:yyyy-MM-dd}");

                        var result = await odataService.FetchAndSaveDataAsync(request);

                        var syncEndTime = DateTime.Now;
                        var duration = (syncEndTime - syncStartTime).TotalSeconds;

                        if (result.Success)
                        {
                            try
                            {
                                // clear old dashboard cache first
                                _dashboardSnapshotService.ClearAllSnapshots();
                                // rebuild fresh snapshots from updated DB
                                await _dashboardSnapshotService.RebuildDefaultSnapshotsAsync();

                                // preload sales target chart cache for current month
                                var today = DateTime.Today;

                                await _dashboardSnapshotService.GetSalesTargetChartAsync(
                                    today.Month,
                                    today.Year,
                                    null
                                );

                                _logger.LogInformation("🔥 Dashboard snapshots and sales chart cache rebuilt after sync");
                            }
                            catch (Exception cacheEx)
                            {
                                _logger.LogError(cacheEx, "❌ Snapshot refresh failed after sync. Keeping old cache where available.");
                            }

                            _logger.LogInformation("========================================");
                            _logger.LogInformation("✅ AUTO-SYNC COMPLETED SUCCESSFULLY");
                            _logger.LogInformation($"📊 Total Records: {result.TotalRecords}");
                            _logger.LogInformation($"📦 Batch ID: {result.BatchId}");
                            _logger.LogInformation($"📝 Message: {result.Message}");
                            _logger.LogInformation($"⏱️  Duration: {duration:F2} seconds");
                            _logger.LogInformation("========================================");

                            var notification = new
                            {
                                success = true,
                                totalRecords = result.TotalRecords,
                                batchId = result.BatchId,
                                syncTime = syncEndTime.ToString("yyyy-MM-dd HH:mm:ss"),
                                duration = Math.Round(duration, 2),
                                message = result.Message ?? $"Sync completed: {result.TotalRecords} records"
                            };

                            // notify UI only AFTER cache rebuild
                            await _hubContext.Clients.All.SendAsync("SyncCompleted", notification, stoppingToken);
                            _logger.LogInformation("📡 SignalR notification sent to all clients");
                        }
                        else
                        {
                            _logger.LogError("========================================");
                            _logger.LogError("❌ AUTO-SYNC FAILED");
                            _logger.LogError($"Error: {result.ErrorMessage}");
                            _logger.LogError($"📝 Message: {result.Message}");
                            _logger.LogError($"⏱️  Duration: {duration:F2} seconds");
                            _logger.LogError("========================================");

                            var errorNotification = new
                            {
                                success = false,
                                error = result.ErrorMessage,
                                syncTime = syncEndTime.ToString("yyyy-MM-dd HH:mm:ss"),
                                duration = Math.Round(duration, 2),
                                message = result.Message ?? "Sync failed"
                            };

                            await _hubContext.Clients.All.SendAsync("SyncFailed", errorNotification, stoppingToken);
                            _logger.LogInformation("📡 SignalR error notification sent to all clients");
                        }
                    }

                    _logger.LogInformation($"⏰ Next sync in {syncIntervalMinutes} minute(s)");
                }
                catch (Exception ex)
                {
                    var syncEndTime = DateTime.Now;
                    var duration = (syncEndTime - syncStartTime).TotalSeconds;

                    _logger.LogError("========================================");
                    _logger.LogError(ex, "❌ CRITICAL ERROR in background sync");
                    _logger.LogError($"⏱️  Duration: {duration:F2} seconds");
                    _logger.LogError("========================================");

                    try
                    {
                        var criticalError = new
                        {
                            success = false,
                            error = ex.Message,
                            syncTime = syncEndTime.ToString("yyyy-MM-dd HH:mm:ss"),
                            duration = Math.Round(duration, 2),
                            message = "Critical sync error"
                        };

                        await _hubContext.Clients.All.SendAsync("SyncFailed", criticalError, stoppingToken);
                        _logger.LogInformation("📡 SignalR critical error notification sent");
                    }
                    catch (Exception hubEx)
                    {
                        _logger.LogError(hubEx, "❌ Error sending SignalR notification");
                    }
                }

                await Task.Delay(TimeSpan.FromMinutes(syncIntervalMinutes), stoppingToken);
            }

            _logger.LogInformation("========================================");
            _logger.LogInformation("🔴 Background Sync Service STOPPED");
            _logger.LogInformation("========================================");
        }
    }
}