# Runtime image
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

# Build image
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

ARG BUILD_CONFIGURATION=Release

WORKDIR /src

# Copy all project files (for restore)
COPY ["Bolt.Catalog.API/Bolt.Catalog.API.csproj", "Bolt.Catalog.API/"]
COPY ["Bolt.Catalog.Application/Bolt.Catalog.Application.csproj", "Bolt.Catalog.Application/"]
COPY ["Bolt.Catalog.Domain/Bolt.Catalog.Domain.csproj", "Bolt.Catalog.Domain/"]
COPY ["Bolt.Catalog.Infrastructure/Bolt.Catalog.Infrastructure.csproj", "Bolt.Catalog.Infrastructure/"]

# Restore API project (it will restore dependencies too)
RUN dotnet restore "Bolt.Catalog.API/Bolt.Catalog.API.csproj"

# Copy full source code
COPY . .

# Build
WORKDIR /src/Bolt.Catalog.API
RUN dotnet build "Bolt.Catalog.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

# Publish
FROM build AS publish

ARG BUILD_CONFIGURATION=Release

WORKDIR /src/Bolt.Catalog.API
RUN dotnet publish "Bolt.Catalog.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# Final runtime image
FROM base AS final

WORKDIR /app

COPY --from=publish /app/publish .

ENTRYPOINT ["dotnet", "Bolt.Catalog.API.dll"]