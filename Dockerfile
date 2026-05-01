# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy solution file
COPY Backend.sln ./

# Copy all .csproj files to maintain directory structure for restore
# This allows for efficient Docker layer caching
COPY ["apps/api-host/Backend.Api.csproj", "apps/api-host/"]
COPY ["libs/backend/modules/ai-assistant/Backend.Modules.AiAssistant.csproj", "libs/backend/modules/ai-assistant/"]
COPY ["libs/backend/modules/analytics/Backend.Modules.Analytics.csproj", "libs/backend/modules/analytics/"]
COPY ["libs/backend/modules/core/Backend.Modules.Core.csproj", "libs/backend/modules/core/"]
COPY ["libs/backend/modules/identity/Backend.Modules.Identity.csproj", "libs/backend/modules/identity/"]
COPY ["libs/backend/shared/Backend.Shared.csproj", "libs/backend/shared/"]

# Restore dependencies
RUN dotnet restore

# Copy the remaining source code
COPY . .

# Build and publish the API host
# We target the specific project file
RUN dotnet publish "apps/api-host/Backend.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Stage 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

# Copy published files from build stage
COPY --from=build /app/publish .

# Set environment variables
ENV ASPNETCORE_URLS=http://+:8080
ENV DOTNET_RUNNING_IN_CONTAINER=true

# Expose the port
EXPOSE 8080

# Set the entry point
# Note: Since the project is Backend.Api.csproj, the output assembly is Backend.Api.dll
ENTRYPOINT ["dotnet", "Backend.Api.dll"]
