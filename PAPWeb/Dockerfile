# See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

# base stage - use official .NET Core SDK-Image as base -> https://github.com/dotnet/dotnet-docker/blob/main/README.aspnet.md
FROM mcr.microsoft.com/dotnet/aspnet:8.0.26 AS base
WORKDIR /app

EXPOSE 80
EXPOSE 443

# Set timezone in your docker image - for Ubuntu images
RUN apt-get update && DEBIAN_FRONTEND=noninteractive apt-get install tzdata
ENV TZ=Europe/Berlin
RUN ln -snf /usr/share/zoneinfo/$TZ /etc/localtime && echo $TZ > /etc/timezone
RUN dpkg-reconfigure --frontend noninteractive tzdata

# Install libldap-2.5-0 and remove the package lists to keep the image small
RUN apt-get update && apt-get install -y libldap-2.5-0 ldap-utils \
    && rm -rf /var/lib/apt/lists/*

# build stage -> https://github.com/dotnet/dotnet-docker/blob/main/README.sdk.md
FROM mcr.microsoft.com/dotnet/sdk:8.0.420 AS build
WORKDIR /src

# Copy branding to target path
ARG PRIVATE_BRANDING=false
ARG GITLAB_NUGET_URL
ARG GITLAB_USER
ARG CACHEBUST=1
ARG VERSION
ARG FILE_VERSION
ARG INFO_VERSION

# Branding feed only when branding is active
RUN --mount=type=secret,id=gitlab_token \
    set -e; \
    echo "cachebust=$CACHEBUST"; \
    echo "PRIVATE_BRANDING=${PRIVATE_BRANDING}"; \
    if [ "${PRIVATE_BRANDING}" = "true" ] && [ -n "${GITLAB_NUGET_URL}" ]; then \
      echo "Adding branding feed: ${GITLAB_NUGET_URL}" ; \
      TOKEN="$(cat /run/secrets/gitlab_token)"; \
      dotnet nuget add source "${GITLAB_NUGET_URL}" \
        --name gitlab-branding \
        --username "${GITLAB_USER:-token}" \
        --password "${TOKEN}" \
        --store-password-in-clear-text; \
    else \
      echo "Skipping branding feed (PRIVATE_BRANDING=${PRIVATE_BRANDING}, GITLAB_NUGET_URL=${GITLAB_NUGET_URL})" ; \
    fi

# Copy project code into image
COPY ["PAPWeb/PAPWeb.csproj", "PAPWeb/"]
COPY ["PAPDomain/PAPDomain.csproj", "PAPDomain/"]
COPY ["PAPIntegration/PAPIntegration.csproj", "PAPIntegration/"]
COPY ["PAPResources/PAPResources.csproj", "PAPResources/"]

# Show nuget sourcses for debugging
RUN dotnet nuget list source

# Restore dependencies and run build
RUN dotnet restore "PAPWeb/PAPWeb.csproj" /p:PrivateBranding=${PRIVATE_BRANDING}
COPY . .
WORKDIR "/src/PAPWeb"

# Build + Publish with Branding-Flag
RUN dotnet build "PAPWeb.csproj" -c Release -o /app/build /p:PrivateBranding=${PRIVATE_BRANDING} /p:Version=$VERSION /p:FileVersion=$FILE_VERSION /p:InformationalVersion=$INFO_VERSION

FROM build AS publish
RUN dotnet publish "PAPWeb.csproj" -c Release -o /app/publish /p:UseAppHost=false /p:PrivateBranding=${PRIVATE_BRANDING} /p:Version=$VERSION /p:FileVersion=$FILE_VERSION /p:InformationalVersion=$INFO_VERSION /p:DebugType=none /p:DebugSymbols=false

FROM base AS final
WORKDIR /app

# Copy the output of the build step into the runtime image
COPY --from=publish /app/publish .

# Set entrypoint execution command for the image / app
ENTRYPOINT ["dotnet", "PAPWeb.dll"]