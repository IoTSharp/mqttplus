FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY src/MQTTPlus/MQTTPlus.csproj src/MQTTPlus/
COPY src/MqttPlus.Server/MqttPlus.Server.csproj src/MqttPlus.Server/
RUN dotnet restore src/MqttPlus.Server/MqttPlus.Server.csproj

COPY . .
RUN dotnet publish src/MqttPlus.Server/MqttPlus.Server.csproj \
    --configuration Release \
    --output /app/publish \
    --no-restore \
    --self-contained false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

ENV ASPNETCORE_URLS=http://0.0.0.0:8080
EXPOSE 8080 1883

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "MQTTPlus.Server.dll"]
