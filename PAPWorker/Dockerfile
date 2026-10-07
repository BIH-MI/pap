# ========================
# Base-Stage (Runtime)
# ========================
FROM mcr.microsoft.com/dotnet/aspnet:8.0.31 AS base
WORKDIR /app
# USER $APP_UID  # Optional, only if you have a special user
EXPOSE 80

# Set timezone in your docker image - for Ubuntu images
ENV TZ=Europe/Berlin
RUN apt-get update \
    && DEBIAN_FRONTEND=noninteractive apt-get install -y tzdata \
    && ln -snf /usr/share/zoneinfo/$TZ /etc/localtime \
    && echo "$TZ" > /etc/timezone \
    && rm -rf /var/lib/apt/lists/*
# ========================
# Build-Stage
# ========================
FROM mcr.microsoft.com/dotnet/sdk:8.0.425 AS build
WORKDIR /src

ARG BUILD_CONFIGURATION=Release
ARG VERSION
ARG FILE_VERSION
ARG INFO_VERSION

# Copy project files and NuGet restore
COPY ["PAPWorker/PAPWorker.csproj", "PAPWorker/"]
COPY ["PAPDomain/PAPDomain.csproj", "PAPDomain/"]
COPY ["PAPIntegration/PAPIntegration.csproj", "PAPIntegration/"]
COPY ["PAPResources/PAPResources.csproj", "PAPResources/"]
RUN dotnet restore "PAPWorker/PAPWorker.csproj"

# Copy and build the remaining code
COPY . .
WORKDIR "/src/PAPWorker"
RUN dotnet build "PAPWorker.csproj" -c $BUILD_CONFIGURATION -o /app/build /p:Version=$VERSION /p:FileVersion=$FILE_VERSION /p:InformationalVersion=$INFO_VERSION

# ========================
# Publish-Stage
# ========================
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "PAPWorker.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:Version=$VERSION /p:FileVersion=$FILE_VERSION /p:InformationalVersion=$INFO_VERSION /p:UseAppHost=false

# ========================
# Final-Stage (Production)
# ========================
FROM base AS final
WORKDIR /app

# Copy published build
COPY --from=publish /app/publish .

# Start worker
ENTRYPOINT ["dotnet", "PAPWorker.dll"]
