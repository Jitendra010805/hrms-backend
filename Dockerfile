# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy all source files
COPY . .

# Restore and publish
RUN dotnet restore "API/HRMS.API/HRMS.API.csproj"
RUN dotnet publish "API/HRMS.API/HRMS.API.csproj" -c Release -o /app/publish

# Stage 2: Lean runtime image
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

# Render injects PORT env var; bind to it
ENV ASPNETCORE_URLS=http://+:${PORT:-8080}
ENV ASPNETCORE_ENVIRONMENT=Production

EXPOSE 8080

ENTRYPOINT ["dotnet", "HRMS.API.dll"]
