# Build stage
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copier la solution
COPY ["Life.sln", "./"]

# Copier les fichiers .csproj
COPY ["src/Life.API/Life.API.csproj", "src/Life.API/"]
COPY ["src/Life.Application/Life.Application.csproj", "src/Life.Application/"]
COPY ["src/Life.Domain/Life.Domain.csproj", "src/Life.Domain/"]
COPY ["src/Life.Infrastructure/Life.Infrastructure.csproj", "src/Life.Infrastructure/"]

# Restaurer les dépendances
RUN dotnet restore "Life.sln"

# Copier le reste
COPY . .

# Build
WORKDIR "/src/src/Life.API"
RUN dotnet build "Life.API.csproj" -c Release -o /app/build

# Publish
FROM build AS publish
WORKDIR "/src/src/Life.API"
RUN dotnet publish "Life.API.csproj" -c Release -o /app/publish

# Runtime
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
EXPOSE 80
EXPOSE 443
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Life.API.dll"]