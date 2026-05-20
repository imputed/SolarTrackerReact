# syntax=docker/dockerfile:1.7

# ---- restore -------------------------------------------------------------
FROM mcr.microsoft.com/dotnet/sdk:10.0-alpine AS restore
WORKDIR /src

COPY SolarTracker.Backend/SolarTracker.Backend.slnx SolarTracker.Backend/Directory.Packages.props SolarTracker.Backend/
COPY SolarTracker.Backend/.config/dotnet-tools.json SolarTracker.Backend/.config/
COPY SolarTracker.Backend/SolarTracker.Backend.Api/SolarTracker.Backend.Api.csproj                       SolarTracker.Backend/SolarTracker.Backend.Api/
COPY SolarTracker.Backend/SolarTracker.Backend.Application/SolarTracker.Backend.Application.csproj       SolarTracker.Backend/SolarTracker.Backend.Application/
COPY SolarTracker.Backend/SolarTracker.Backend.Domain/SolarTracker.Backend.Domain.csproj                 SolarTracker.Backend/SolarTracker.Backend.Domain/
COPY SolarTracker.Backend/SolarTracker.Backend.Infrastructure/SolarTracker.Backend.Infrastructure.csproj SolarTracker.Backend/SolarTracker.Backend.Infrastructure/
COPY SolarTracker.Backend/SolarTracker.Backend.IoC/SolarTracker.Backend.IoC.csproj                       SolarTracker.Backend/SolarTracker.Backend.IoC/
COPY SolarTracker.Contracts/SolarTracker.SoCContracts/SolarTracker.SoCContracts.csproj                   SolarTracker.Contracts/SolarTracker.SoCContracts/

RUN dotnet restore SolarTracker.Backend/SolarTracker.Backend.Api/SolarTracker.Backend.Api.csproj

# ---- build ---------------------------------------------------------------
FROM restore AS build
WORKDIR /src

COPY SolarTracker.Backend/ SolarTracker.Backend/
COPY SolarTracker.Contracts/ SolarTracker.Contracts/

RUN dotnet publish SolarTracker.Backend/SolarTracker.Backend.Api/SolarTracker.Backend.Api.csproj \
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

ENTRYPOINT ["dotnet", "SolarTracker.Backend.Api.dll"]
