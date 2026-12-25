# --- Stage 1: Build the Application ---
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Install Node.js for frontend assets
RUN apt-get update && apt-get install -y curl && \
    curl -fsSL https://deb.nodesource.com/setup_20.x | bash - && \
    apt-get install -y nodejs

# Copy everything over
COPY . .

# Find and publish the server project directly, bypassing the broken .sln paths
RUN find . -name "*.Server.csproj" -exec dotnet publish -c Release -o /app/publish {} \;

# --- Stage 2: Runtime Image ---
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://0.0.0.0:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "FrontEndObjectAGI.Server.dll"]
