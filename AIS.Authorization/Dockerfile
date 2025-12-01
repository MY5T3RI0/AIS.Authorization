# Базовый образ
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER root
RUN apt-get update && apt-get install -y telnet \
	&& mkdir -p /root/.aspnet/DataProtection-Keys && chmod -R 777 /root/.aspnet/DataProtection-Keys
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

# Сборка
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION
ARG PROJECT_NAME
WORKDIR /src
COPY ["${PROJECT_NAME}.csproj", "./"]
RUN dotnet restore "./${PROJECT_NAME}.csproj"
COPY . .
RUN dotnet build "./${PROJECT_NAME}.csproj" -c $BUILD_CONFIGURATION -o /app/build

# Публикация
FROM build AS publish
ARG BUILD_CONFIGURATION
ARG PROJECT_NAME
RUN dotnet publish "./${PROJECT_NAME}.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# Финальный контейнер
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "AIS.Authorization.dll"]