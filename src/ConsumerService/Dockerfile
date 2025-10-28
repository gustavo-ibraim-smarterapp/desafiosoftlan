FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copiar arquivos de projeto
COPY src/ConsumerService/ConsumerService.csproj src/ConsumerService/
COPY src/ConsumerService.Domain/ConsumerService.Domain.csproj src/ConsumerService.Domain/
COPY src/ConsumerService.Application/ConsumerService.Application.csproj src/ConsumerService.Application/
COPY src/ConsumerService.Infrastructure/ConsumerService.Infrastructure.csproj src/ConsumerService.Infrastructure/

# Restorex1
RUN dotnet restore src/ConsumerService/ConsumerService.csproj

# Copiar código fonte
COPY src/ConsumerService/ src/ConsumerService/
COPY src/ConsumerService.Domain/ src/ConsumerService.Domain/
COPY src/ConsumerService.Application/ src/ConsumerService.Application/
COPY src/ConsumerService.Infrastructure/ src/ConsumerService.Infrastructure/

# Build
RUN dotnet build src/ConsumerService/ConsumerService.csproj -c Release -o /app/build

FROM build AS publish
RUN dotnet publish src/ConsumerService/ConsumerService.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENV ASPNETCORE_ENVIRONMENT=Production
ENTRYPOINT ["dotnet", "ConsumerService.dll"]

