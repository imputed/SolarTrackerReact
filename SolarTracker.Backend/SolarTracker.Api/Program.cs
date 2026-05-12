using Microsoft.AspNetCore.Http.Json;
using Microsoft.EntityFrameworkCore;
using FluentValidation;
using Scalar.AspNetCore;
using SolarTracker.Api.Endpoints;
using SolarTracker.Api.Exceptions;
using SolarTracker.Api.Serialization;
using SolarTracker.Infrastructure.Persistence;
using SolarTracker.IoC;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddValidatorsFromAssembly(typeof(ApiEndpointRegistration).Assembly);
builder.Services.ConfigureHttpJsonOptions(static options =>
    options.SerializerOptions.TypeInfoResolverChain.Insert(0, SolarTrackerJsonSerializerContext.Default));

builder.Services.AddOpenApi();
builder.Services.AddSolarApplication();
builder.Services.AddSolarInfrastructure(builder.Configuration);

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

app.MapSolarTrackerApiEndpoints();

app.Run();

public partial class Program;
