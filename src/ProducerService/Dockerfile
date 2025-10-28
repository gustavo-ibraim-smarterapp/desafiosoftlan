FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copiar arquivos de projeto
COPY src/ProducerService/ProducerService.csproj src/ProducerService/
COPY src/ProducerService.Domain/ProducerService.Domain.csproj src/ProducerService.Domain/
COPY src/ProducerService.Application/ProducerService.Application.csproj src/ProducerService.Application/
COPY src/ProducerService.Infrastructure/ProducerService.Infrastructure.csproj src/ProducerService.Infrastructure/

# Restore
RUN dotnet restore src/ProducerService/ProducerService.csproj

# Copiar código fonte
COPY src/ProducerService/ src/ProducerService/
COPY src/ProducerService.Domain/ src/ProducerService.Domain/
COPY src/ProducerService.Application/ src/ProducerService.Application/
COPY src/ProducerService.Infrastructure/ src/ProducerService.Infrastructure/

# Build
RUN dotnet build src/ProducerService/ProducerService.csproj -c Release -o /app/build

FROM build AS publish
RUN dotnet publish src/ProducerService/ProducerService.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENV ASPNETCORE_ENVIRONMENT=Production
ENTRYPOINT ["dotnet", "ProducerService.dll"]

