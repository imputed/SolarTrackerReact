using SolarTracker.SoCInterface.Presentation.Composition;

HostApplicationBuilder builder = Host.CreateApplicationBuilder(args);

builder.Services.AddSoCInterfaceApplication();
builder.Services.AddSoCInterfaceInfrastructure(builder.Configuration);
builder.Services.AddSoCInterfacePresentation(builder.Configuration);

IHost host = builder.Build();
await host.RunAsync().ConfigureAwait(false);
