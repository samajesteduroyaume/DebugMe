# Utiliser l'image SDK pour la compilation
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copier les fichiers de projet
COPY ["src/DebugMe.API/DebugMe.API.csproj", "src/DebugMe.API/"]
COPY ["src/DebugMe.Core/DebugMe.Core.csproj", "src/DebugMe.Core/"]
COPY ["src/DebugMe.Infrastructure/DebugMe.Infrastructure.csproj", "src/DebugMe.Infrastructure/"]
COPY ["src/DebugMe.Shared/DebugMe.Shared.csproj", "src/DebugMe.Shared/"]

# Restaurer les dépendances
RUN dotnet restore "src/DebugMe.API/DebugMe.API.csproj"

# Copier tout le reste
COPY . .
WORKDIR "/src/src/DebugMe.API"

# Compiler et publier
RUN dotnet build "DebugMe.API.csproj" -c Release -o /app/build
RUN dotnet publish "DebugMe.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Image finale pour l'exécution
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "DebugMe.API.dll"]
