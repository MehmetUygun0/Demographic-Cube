FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src

COPY Directory.Build.props ./
COPY src/DemographicCube.Domain/DemographicCube.Domain.csproj src/DemographicCube.Domain/
COPY src/DemographicCube.Application/DemographicCube.Application.csproj src/DemographicCube.Application/
COPY src/DemographicCube.Infrastructure/DemographicCube.Infrastructure.csproj src/DemographicCube.Infrastructure/
COPY src/DemographicCube.Api/DemographicCube.Api.csproj src/DemographicCube.Api/
RUN dotnet restore src/DemographicCube.Api/DemographicCube.Api.csproj

COPY src/ src/
RUN dotnet publish src/DemographicCube.Api/DemographicCube.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS final
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

COPY --from=build --chown=$APP_UID:$APP_UID /app/publish .
RUN mkdir -p /app/logs && chown -R $APP_UID:$APP_UID /app/logs

USER $APP_UID
ENTRYPOINT ["dotnet", "DemographicCube.Api.dll"]
