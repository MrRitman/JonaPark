# Etapa de construcción
FROM mcr.microsoft.com/dotnet/sdk:7.0 AS build
WORKDIR /src

# Copiamos el proyecto y restauramos dependencias
COPY ["JonaPark.csproj", "./"]
RUN dotnet restore "JonaPark.csproj"

# Copiamos el resto del código y compilamos
COPY . .
WORKDIR "/src"
RUN dotnet publish -c Release -o /app/publish

# Etapa final
FROM mcr.microsoft.com/dotnet/aspnet:7.0 AS runtime
WORKDIR /app

# Instalar curl y wait-for-it
RUN apt-get update && apt-get install -y curl && \
    curl -o /wait-for-it.sh https://raw.githubusercontent.com/vishnubob/wait-for-it/master/wait-for-it.sh && \
    chmod +x /wait-for-it.sh

COPY --from=build /app/publish .

# Esperar a que PostgreSQL esté disponible antes de arrancar
ENTRYPOINT ["/wait-for-it.sh", "db:5432", "--", "dotnet", "JonaPark.dll"]

EXPOSE 80