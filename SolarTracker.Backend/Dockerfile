# syntax=docker/dockerfile:1.7

# ---- restore -------------------------------------------------------------
FROM mcr.microsoft.com/dotnet/sdk:10.0-alpine AS restore
WORKDIR /src

COPY SolarTracker.Backend/SolarTracker.slnx SolarTracker.Backend/Directory.Packages.props SolarTracker.Backend/
COPY SolarTracker.Backend/SolarTracker.Api/SolarTracker.Api.csproj                       SolarTracker.Backend/SolarTracker.Api/
COPY SolarTracker.Backend/SolarTracker.Application/SolarTracker.Application.csproj       SolarTracker.Backend/SolarTracker.Application/
COPY SolarTracker.Backend/SolarTracker.Domain/SolarTracker.Domain.csproj                 SolarTracker.Backend/SolarTracker.Domain/
COPY SolarTracker.Backend/SolarTracker.Infrastructure/SolarTracker.Infrastructure.csproj SolarTracker.Backend/SolarTracker.Infrastructure/
COPY SolarTracker.Backend/SolarTracker.IoC/SolarTracker.IoC.csproj                       SolarTracker.Backend/SolarTracker.IoC/
COPY SolarTracker.Backend/SolarTracker.Tests/SolarTracker.Tests.csproj                   SolarTracker.Backend/SolarTracker.Tests/
COPY SolarTracker.Contracts/SolarTracker.SoCContracts/SolarTracker.SoCContracts.csproj   SolarTracker.Contracts/SolarTracker.SoCContracts/

RUN dotnet restore SolarTracker.Backend/SolarTracker.Api/SolarTracker.Api.csproj

# ---- build ---------------------------------------------------------------
FROM restore AS build
WORKDIR /src

COPY SolarTracker.Backend/ SolarTracker.Backend/
COPY SolarTracker.Contracts/ SolarTracker.Contracts/

RUN dotnet publish SolarTracker.Backend/SolarTracker.Api/SolarTracker.Api.csproj \
        -c Release \
        -o /app/publish \
        --no-restore \
        /p:UseAppHost=false

# ---- final ---------------------------------------------------------------
FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine AS final

ENV ASPNETCORE_URLS=http://+:8080 \
    ASPNETCORE_ENVIRONMENT=Production \
    DOTNET_RUNNING_IN_CONTAINER=true \
    DOTNET_GENERATE_ASPNET_CERTIFICATE=false \
    DOTNET_NOLOGO=true

RUN mkdir -p /data /var/log/solartracker \
    && chown -R $APP_UID:$APP_UID /data /var/log/solartracker

WORKDIR /app
COPY --from=build --chown=$APP_UID:$APP_UID /app/publish ./

USER $APP_UID

EXPOSE 8080
VOLUME ["/data", "/var/log/solartracker"]

HEALTHCHECK --interval=30s --timeout=3s --start-period=20s --retries=3 \
    CMD wget -qO- http://localhost:8080/health || exit 1

ENTRYPOINT ["dotnet", "SolarTracker.Api.dll"]
