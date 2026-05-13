# syntax=docker/dockerfile:1.7

# ---- restore -------------------------------------------------------------
FROM mcr.microsoft.com/dotnet/sdk:10.0-alpine AS restore
WORKDIR /src

COPY SolarTracker.slnx Directory.Packages.props ./
COPY SolarTracker.Api/SolarTracker.Api.csproj                       SolarTracker.Api/
COPY SolarTracker.Application/SolarTracker.Application.csproj       SolarTracker.Application/
COPY SolarTracker.Domain/SolarTracker.Domain.csproj                 SolarTracker.Domain/
COPY SolarTracker.Infrastructure/SolarTracker.Infrastructure.csproj SolarTracker.Infrastructure/
COPY SolarTracker.IoC/SolarTracker.IoC.csproj                       SolarTracker.IoC/
COPY SolarTracker.Tests/SolarTracker.Tests.csproj                   SolarTracker.Tests/

RUN dotnet restore SolarTracker.Api/SolarTracker.Api.csproj

# ---- build ---------------------------------------------------------------
FROM restore AS build
WORKDIR /src

COPY . .

RUN dotnet publish SolarTracker.Api/SolarTracker.Api.csproj \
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
