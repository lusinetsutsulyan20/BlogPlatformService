# ===== BASE IMAGE =====
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

# ===== BUILD =====
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Պատճենիր csproj-ը և restore
COPY *.csproj ./
RUN dotnet restore

# Պատճենիր ամբողջ կոդը
COPY . ./
RUN dotnet publish -c Release -o /app/publish --no-restore

# ===== FINAL IMAGE =====
FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "NotificationService.dll"]