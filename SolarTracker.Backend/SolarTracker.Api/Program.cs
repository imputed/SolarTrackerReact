using Microsoft.AspNetCore.Http.Json;
using Microsoft.EntityFrameworkCore;
using FluentValidation;
using Scalar.AspNetCore;
using SolarTracker.Api.Endpoints;
using SolarTracker.Api.Exceptions;
using SolarTracker.Api.Realtime;
using SolarTracker.Api.Serialization;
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

using (IServiceScope scope = app.Services.CreateScope())
{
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

app.Run();

public partial class Program;
