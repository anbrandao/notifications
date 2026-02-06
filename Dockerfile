FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

COPY notifications-api/notifications-api.csproj notifications-api/
COPY contracts/Contracts.csproj contracts/

RUN dotnet restore notifications-api/notifications-api.csproj

COPY notifications-api/ notifications-api/
COPY contracts/ contracts/

WORKDIR /src/notifications-api
RUN dotnet build notifications-api.csproj -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
WORKDIR /src/notifications-api
RUN dotnet publish notifications-api.csproj -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
ENV ASPNETCORE_URLS=http://0.0.0.0:8080
EXPOSE 8080
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "notifications-api.dll"]
