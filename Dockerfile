# Etapa de construcción
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copiar csproj y restaurar dependencias
COPY ["JonaPark.csproj", "./"]
RUN dotnet restore "JonaPark.csproj"

# Copiar el resto del código y publicar
COPY . .
RUN dotnet publish -c Release -o /app/publish

# Etapa final
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app

# Instalar curl y wait-for-it para esperar a PostgreSQL
RUN apt-get update && apt-get install -y curl && \
    curl -o /wait-for-it.sh https://raw.githubusercontent.com/vishnubob/wait-for-it/master/wait-for-it.sh && \
    chmod +x /wait-for-it.sh

COPY --from=build /app/publish .

# Esperar a que la DB esté lista y lanzar la app
ENTRYPOINT ["/wait-for-it.sh", "db:5432", "--", "dotnet", "JonaPark.dll"]

EXPOSE 80