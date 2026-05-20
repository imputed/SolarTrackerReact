using SolarTracker.SoCInterface.Presentation.Composition;

HostApplicationBuilder builder = Host.CreateApplicationBuilder(args);

builder.Logging.AddSimpleConsole(options =>
{
    options.SingleLine = true;
    options.TimestampFormat = "HH:mm:ss ";
});

builder.Services.AddSoCInterfaceApplication();
builder.Services.AddSoCInterfaceInfrastructure(builder.Configuration);
builder.Services.AddSoCInterfacePresentation(builder.Configuration);

IHost host = builder.Build();
await host.RunAsync().ConfigureAwait(false);
