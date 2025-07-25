# Etapa 1: Build
FROM mcr.microsoft.com/dotnet/sdk:7.0 AS build
WORKDIR /src

# Copiar el archivo .csproj y restaurar dependencias
COPY ["JonaPark/JonaPark.csproj", "JonaPark/"]
RUN dotnet restore "JonaPark/JonaPark.csproj"

# Copiar el resto de archivos y compilar
COPY . .
WORKDIR "/src/JonaPark"
RUN dotnet publish "JonaPark.csproj" -c Release -o /app/publish

# Etapa 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:7.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

# Exponer puerto por defecto
EXPOSE 80

# Comando de inicio
ENTRYPOINT ["dotnet", "JonaPark.dll"]