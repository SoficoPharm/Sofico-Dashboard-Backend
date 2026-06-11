#region 21042026
//using Microsoft.EntityFrameworkCore;
//using DBSales.Services;
//using DBSales.BackgroundServices;
//using DBSales.Hubs;
//using System;
//using System.Linq;

//var builder = WebApplication.CreateBuilder(args);

//builder.Services.AddControllers();
//builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen(c =>
//{
//    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
//    {
//        Title = "OData Integration API - Optimized",
//        Version = "v2",
//        Description = "Optimized for Large Data Volumes"
//    });
//});

//// ✅ FIX: protect against null/empty connection string (solves CS8604)
//var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
//if (string.IsNullOrWhiteSpace(connectionString))
//    throw new InvalidOperationException("Missing connection string: DefaultConnection");

//builder.Services.AddDbContext<AppDbContext>(options =>
//    options.UseSqlServer(
//        connectionString,
//        sqlOptions =>
//        {
//            sqlOptions.CommandTimeout(600);
//            sqlOptions.EnableRetryOnFailure(3);
//        }
//    )
//);

//builder.Services.AddHttpClient<ODataService>((serviceProvider, client) =>
//{
//    var logger = serviceProvider.GetRequiredService<ILogger<Program>>();

//    client.Timeout = TimeSpan.FromMinutes(30);
//    client.DefaultRequestHeaders.ConnectionClose = false;

//    logger.LogInformation("========================================");
//    logger.LogInformation($"⏱️  HttpClient Timeout: {client.Timeout.TotalMinutes} minutes");
//    logger.LogInformation("🔗 Keep-Alive: Enabled");
//    logger.LogInformation("========================================");
//})
//.ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
//{
//    AutomaticDecompression = System.Net.DecompressionMethods.GZip | System.Net.DecompressionMethods.Deflate,
//    MaxConnectionsPerServer = 5,
//    AllowAutoRedirect = true,
//    MaxAutomaticRedirections = 5,
//    UseProxy = false,
//})
//.SetHandlerLifetime(TimeSpan.FromMinutes(10));

//builder.Services.AddMemoryCache();
//builder.Services.AddScoped<TargetService>();

//builder.Services.AddSignalR();
//builder.Services.AddHostedService<DataSyncBackgroundService>();

//builder.Services.AddCors(options =>
//{
//    options.AddPolicy("AllowAngular", policy =>
//    {
//        policy.WithOrigins(
//            "http://localhost:4200",
//            "http://localhost:4300",

//            "http://107.161.65.185",
//            "http://107.161.65.185:4200",
//            "http://107.161.65.185:80",
//            "http://107.161.65.185:8080",

//            "https://sapdashboard.soficopharm.net",
//            "https://odataapi.soficopharm.net"
//        )
//        .AllowAnyHeader()
//        .AllowAnyMethod()
//        .AllowCredentials();
//    });
//});

//var app = builder.Build();

//using (var scope = app.Services.CreateScope())
//{
//    var services = scope.ServiceProvider;
//    var logger = services.GetRequiredService<ILogger<Program>>();

//    try
//    {
//        logger.LogInformation("🔄 Applying database migrations...");
//        var context = services.GetRequiredService<AppDbContext>();
//        context.Database.Migrate();
//        logger.LogInformation("✅ Database migrations applied!");

//        // ✅ log server/db from the safe connectionString we validated
//        var serverName = connectionString.Split(';').FirstOrDefault(x => x.Trim().StartsWith("Server=", StringComparison.OrdinalIgnoreCase));
//        var dbName = connectionString.Split(';').FirstOrDefault(x => x.Trim().StartsWith("Database=", StringComparison.OrdinalIgnoreCase));

//        logger.LogInformation($"📊 {serverName}");
//        logger.LogInformation($"🗄️ {dbName}");

//        var recordCount = context.ZVA05Data.Count();
//        logger.LogInformation($"📈 Total Records: {recordCount:N0}");
//    }
//    catch (Exception ex)
//    {
//        logger.LogError(ex, "❌ Database migration error");
//    }
//}

//app.UseSwagger();
//app.UseSwaggerUI(c =>
//{
//    c.SwaggerEndpoint("/swagger/v1/swagger.json", "OData Integration API v2");
//    c.RoutePrefix = "swagger";
//});

//app.UseCors("AllowAngular");
//app.UseAuthorization();

//app.MapHub<DataSyncHub>("/hubs/datasync");
//app.MapControllers();

//var environment = app.Environment.EnvironmentName;
//var urls = app.Urls.Any() ? string.Join(", ", app.Urls) : "Default URLs";

//app.Logger.LogInformation("========================================");
//app.Logger.LogInformation("🚀 OData Integration API v2 - OPTIMIZED");
//app.Logger.LogInformation($"🌍 Environment: {environment}");
//app.Logger.LogInformation($"📍 Listening on: {urls}");
//app.Logger.LogInformation("📍 Swagger: /swagger");
//app.Logger.LogInformation("📡 SignalR: /hubs/datasync");
//app.Logger.LogInformation("========================================");

//app.Run(); 
#endregion

using Microsoft.EntityFrameworkCore;
using DBSales.Services;
using DBSales.BackgroundServices;
using DBSales.Hubs;
using System;
using System.Linq;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "OData Integration API - Optimized",
        Version = "v2",
        Description = "Optimized for Large Data Volumes"
    });
});

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrWhiteSpace(connectionString))
    throw new InvalidOperationException("Missing connection string: DefaultConnection");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        connectionString,
        sqlOptions =>
        {
            sqlOptions.CommandTimeout(600);
            sqlOptions.EnableRetryOnFailure(3);
        }
    )
);

builder.Services.AddHttpClient<ODataService>((serviceProvider, client) =>
{
    var logger = serviceProvider.GetRequiredService<ILogger<Program>>();

    client.Timeout = TimeSpan.FromMinutes(30);
    client.DefaultRequestHeaders.ConnectionClose = false;

    logger.LogInformation("========================================");
    logger.LogInformation($"⏱️  HttpClient Timeout: {client.Timeout.TotalMinutes} minutes");
    logger.LogInformation("🔗 Keep-Alive: Enabled");
    logger.LogInformation("========================================");
})
.ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
{
    AutomaticDecompression = System.Net.DecompressionMethods.GZip | System.Net.DecompressionMethods.Deflate,
    MaxConnectionsPerServer = 5,
    AllowAutoRedirect = true,
    MaxAutomaticRedirections = 5,
    UseProxy = false,
})
.SetHandlerLifetime(TimeSpan.FromMinutes(10));

builder.Services.AddMemoryCache();

builder.Services.AddScoped<TargetService>();

// NEW
builder.Services.AddSingleton<DashboardSnapshotService>();

builder.Services.AddSignalR();
builder.Services.AddHostedService<DataSyncBackgroundService>();
builder.Services.AddScoped<CollectionService>();
builder.Services.AddScoped<ZStockService>();
builder.Services.AddScoped<StockSummaryService>();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        policy.WithOrigins(
            "http://localhost:4200",
            "http://localhost:4300",

            "http://107.161.65.185",
            "http://107.161.65.185:4200",
            "http://107.161.65.185:80",
            "http://107.161.65.185:8080",

            "https://sapdashboard.soficopharm.net",
            "https://odataapi.soficopharm.net"
        )
        .AllowAnyHeader()
        .AllowAnyMethod()
        .AllowCredentials();
    });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var logger = services.GetRequiredService<ILogger<Program>>();

    try
    {
        logger.LogInformation("🔄 Applying database migrations...");
        var context = services.GetRequiredService<AppDbContext>();
        context.Database.Migrate();
        logger.LogInformation("✅ Database migrations applied!");

        var serverName = connectionString.Split(';')
            .FirstOrDefault(x => x.Trim().StartsWith("Server=", StringComparison.OrdinalIgnoreCase));
        var dbName = connectionString.Split(';')
            .FirstOrDefault(x => x.Trim().StartsWith("Database=", StringComparison.OrdinalIgnoreCase));

        logger.LogInformation($"📊 {serverName}");
        logger.LogInformation($"🗄️ {dbName}");

        var recordCount = context.ZVA05Data.Count();
        logger.LogInformation($"📈 Total Records: {recordCount:N0}");
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "❌ Database migration error");
    }
}

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "OData Integration API v1");
    c.RoutePrefix = "swagger";
});

app.UseRouting();

app.UseCors("AllowAngular");

app.MapControllers();
app.MapHub<DataSyncHub>("/hubs/datasync");

app.Run();