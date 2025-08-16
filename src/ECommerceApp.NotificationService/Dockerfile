# Build stage
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy csproj files and restore dependencies
COPY ["src/ECommerceApp.NotificationService/ECommerceApp.NotificationService.csproj", "src/ECommerceApp.NotificationService/"]
COPY ["src/ECommerceApp.Core/ECommerceApp.Core.csproj", "src/ECommerceApp.Core/"]
COPY ["src/ECommerceApp.Infrastructure/ECommerceApp.Infrastructure.csproj", "src/ECommerceApp.Infrastructure/"]

RUN dotnet restore "src/ECommerceApp.NotificationService/ECommerceApp.NotificationService.csproj"

# Copy all source code
COPY . .

# Build the application
WORKDIR "/src/src/ECommerceApp.NotificationService"
RUN dotnet build "ECommerceApp.NotificationService.csproj" -c Release -o /app/build

# Publish stage
FROM build AS publish
RUN dotnet publish "ECommerceApp.NotificationService.csproj" -c Release -o /app/publish

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app

# Install curl for health checks
RUN apt-get update && apt-get install -y curl && rm -rf /var/lib/apt/lists/*

COPY --from=publish /app/publish .

EXPOSE 8080
ENTRYPOINT ["dotnet", "ECommerceApp.NotificationService.dll"]
