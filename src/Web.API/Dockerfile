FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Copiar arquivos de projeto
COPY src/Web.API/Web.API.csproj src/Web.API/
COPY src/Web.API.Domain/Web.API.Domain.csproj src/Web.API.Domain/
COPY src/Web.API.Application/Web.API.Application.csproj src/Web.API.Application/
COPY src/Web.API.Infrastructure/Web.API.Infrastructure.csproj src/Web.API.Infrastructure/

# Restore
RUN dotnet restore src/Web.API/Web.API.csproj

# Copiar código fonte
COPY src/Web.API/ src/Web.API/
COPY src/Web.API.Domain/ src/Web.API.Domain/
COPY src/Web.API.Application/ src/Web.API.Application/
COPY src/Web.API.Infrastructure/ src/Web.API.Infrastructure/

# Build
RUN dotnet build src/Web.API/Web.API.csproj -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
RUN dotnet publish src/Web.API/Web.API.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENV ASPNETCORE_ENVIRONMENT=Production
ENTRYPOINT ["dotnet", "Web.API.dll"]

