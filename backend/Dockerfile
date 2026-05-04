# syntax=docker/dockerfile:1
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY src/NPS.Domain/NPS.Domain.csproj src/NPS.Domain/
COPY src/NPS.Application/NPS.Application.csproj src/NPS.Application/
COPY src/NPS.Infrastructure/NPS.Infrastructure.csproj src/NPS.Infrastructure/
COPY src/NPS.Api/NPS.Api.csproj src/NPS.Api/

RUN dotnet restore src/NPS.Api/NPS.Api.csproj

COPY database/ database/
COPY src/ src/

RUN dotnet publish src/NPS.Api/NPS.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "NPS.Api.dll"]
