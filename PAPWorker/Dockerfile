# ========================
# Base-Stage (Runtime)
# ========================
FROM mcr.microsoft.com/dotnet/aspnet:8.0.24 AS base
WORKDIR /app
# USER $APP_UID  # Optional, only if you have a special user
EXPOSE 80

# ========================
# Build-Stage
# ========================
FROM mcr.microsoft.com/dotnet/sdk:8.0.418 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Copy project files and NuGet restore
COPY ["PAPWorker/PAPWorker.csproj", "PAPWorker/"]
COPY ["PAPDomain/PAPDomain.csproj", "PAPDomain/"]
COPY ["PAPIntegration/PAPIntegration.csproj", "PAPIntegration/"]
RUN dotnet restore "PAPWorker/PAPWorker.csproj"

# Copy and build the remaining code
COPY . .
WORKDIR "/src/PAPWorker"
RUN dotnet build "PAPWorker.csproj" -c $BUILD_CONFIGURATION -o /app/build

# ========================
# Publish-Stage
# ========================
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "PAPWorker.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# ========================
# Final-Stage (Production)
# ========================
FROM base AS final
WORKDIR /app

# Copy published build
COPY --from=publish /app/publish .

# Start worker
ENTRYPOINT ["dotnet", "PAPWorker.dll"]
