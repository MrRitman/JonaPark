# Etapa 1: build
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copia el archivo de proyecto y restaura dependencias
COPY ["JonaPark.csproj", "./"]
RUN dotnet restore "JonaPark.csproj"

# Copia el resto del código fuente
COPY . .

# Publica el proyecto en modo Release
RUN dotnet publish "JonaPark.csproj" -c Release -o /app/publish

# Etapa 2: runtime
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app

# Copia los archivos publicados desde la etapa de build
COPY --from=build /app/publish .

# Expone el puerto (cámbialo si usas otro)
EXPOSE 80

# Comando para arrancar la app
ENTRYPOINT ["dotnet", "JonaPark.dll"]