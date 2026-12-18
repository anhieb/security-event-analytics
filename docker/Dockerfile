# Multi-Stage-Build: im SDK-Image bauen, im schlanken Runtime-Image ausführen
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY src/SecurityEventAnalytics.Api/SecurityEventAnalytics.Api.csproj src/SecurityEventAnalytics.Api/
RUN dotnet restore src/SecurityEventAnalytics.Api/SecurityEventAnalytics.Api.csproj
COPY src/ src/
RUN dotnet publish src/SecurityEventAnalytics.Api/SecurityEventAnalytics.Api.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "SecurityEventAnalytics.Api.dll"]
