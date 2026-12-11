# Stage 1: Build & publish
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY Directory.Build.props ./
COPY .editorconfig ./
COPY TrackTask.sln ./
COPY src/TrackTask.Domain/TrackTask.Domain.csproj src/TrackTask.Domain/
COPY src/TrackTask.Application/TrackTask.Application.csproj src/TrackTask.Application/
COPY src/TrackTask.Infrastructure/TrackTask.Infrastructure.csproj src/TrackTask.Infrastructure/
COPY src/TrackTask.Api/TrackTask.Api.csproj src/TrackTask.Api/

RUN dotnet restore src/TrackTask.Api/TrackTask.Api.csproj

COPY src/ src/
RUN dotnet publish src/TrackTask.Api/TrackTask.Api.csproj -c Release -o /app/publish --no-restore

# Stage 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

COPY --from=build /app/publish ./

USER $APP_UID
ENTRYPOINT ["dotnet", "TrackTask.Api.dll"]
