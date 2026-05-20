using Microsoft.AspNetCore.Http.Json;
using Microsoft.EntityFrameworkCore;
using FluentValidation;
using Scalar.AspNetCore;
using Serilog;
using SolarTracker.Api.Endpoints;
using SolarTracker.Api.Exceptions;
using SolarTracker.Api.Logging;
using SolarTracker.Api.Realtime;
using SolarTracker.Api.Serialization;
using SolarTracker.Application.Enums;
using SolarTracker.Infrastructure.Persistence;
using SolarTracker.IoC;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.ConfigureKestrel(static kestrel =>
{
    kestrel.Limits.MaxRequestBodySize = 128 * 1024;
    kestrel.Limits.MaxRequestHeadersTotalSize = 16 * 1024;
    kestrel.Limits.MaxConcurrentConnections = 200;
    kestrel.Limits.MaxConcurrentUpgradedConnections = 50;
});

builder.Services
    .AddOptions<LogFileRetentionOptions>()
    .Bind(builder.Configuration.GetSection(LogFileRetentionOptions.SectionName))
    .ValidateDataAnnotations()
    .ValidateOnStart();

LogFileRetentionOptions logRetention = builder.Configuration
    .GetSection(LogFileRetentionOptions.SectionName)
    .Get<LogFileRetentionOptions>() ?? new LogFileRetentionOptions();

Directory.CreateDirectory(logRetention.Directory);

builder.Host.UseSerilog((context, _, configuration) => configuration
    .ReadFrom.Configuration(context.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File(
        path: Path.Combine(logRetention.Directory, "solartracker-.log"),
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: logRetention.RetentionDays,
        rollOnFileSizeLimit: false,
        shared: true));

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddValidatorsFromAssembly(typeof(ApiEndpointRegistration).Assembly);
builder.Services.ConfigureHttpJsonOptions(static options =>
    options.SerializerOptions.TypeInfoResolverChain.Insert(0, SolarTrackerJsonSerializerContext.Default));

builder.Services.AddHealthChecks();
builder.Services.AddOpenApi();
builder.Services.AddSolarApplication();
builder.Services.AddSolarInfrastructure(builder.Configuration);
builder.Services.AddSoCInterfaceAuthentication();
builder.Services.AddAuthorization();
builder.Services.AddSoCInterfaceRealtime(builder.Configuration);
builder.Services.AddSoCInterfacePorts(builder.Configuration);

var app = builder.Build();

if (!app.Environment.IsEnvironment("IntegrationTests"))
{
    using IServiceScope scope = app.Services.CreateScope();
    SolarTrackerDbContext dbContext = scope.ServiceProvider.GetRequiredService<SolarTrackerDbContext>();
    await dbContext.Database.MigrateAsync();
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseExceptionHandler();
app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapHealthChecks("/health");
app.MapSolarTrackerApiEndpoints();
app.MapSolarTrackerRealtimeEndpoints();

SoCInterfaceOptions socInterfaceOptions = app.Configuration
    .GetSection(SoCInterfaceOptions.SectionName)
    .Get<SoCInterfaceOptions>() ?? new SoCInterfaceOptions();
var startupLogger = app.Services
    .GetRequiredService<ILoggerFactory>()
    .CreateLogger("SolarTracker.Api.Startup");
if (socInterfaceOptions.Mode == SoCInterfaceMode.Fake)
    ApiLog.SoCInterfaceFakeModeActive(startupLogger);
else
    ApiLog.SoCInterfaceSignalRModeActive(startupLogger);

app.Run();

public partial class Program;
