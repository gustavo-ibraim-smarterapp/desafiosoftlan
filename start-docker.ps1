# Script para iniciar e testar o DesafioBackend no Docker
# Execute: .\start-docker.ps1

Write-Host "================================================" -ForegroundColor Cyan
Write-Host "   DESAFIOBACKEND - DOCKER COMPOSE" -ForegroundColor Cyan
Write-Host "================================================" -ForegroundColor Cyan
Write-Host ""

# Verificar se Docker está rodando
Write-Host "Verificando Docker..." -ForegroundColor Yellow
try {
    docker info | Out-Null
    Write-Host "✓ Docker está rodando" -ForegroundColor Green
} catch {
    Write-Host "✗ Docker não está rodando. Por favor, inicie o Docker Desktop." -ForegroundColor Red
    exit 1
}

Write-Host ""

# Parar containers existentes
Write-Host "Parando containers existentes..." -ForegroundColor Yellow
docker compose down | Out-Null
Write-Host "✓ Containers parados" -ForegroundColor Green

Write-Host ""
Write-Host "Construindo e iniciando todos os containers..." -ForegroundColor Yellow
Write-Host "Isso pode levar alguns minutos..." -ForegroundColor Gray
Write-Host ""

# Build e subir
Write-Host "Iniciando infraestrutura..." -ForegroundColor Cyan
docker compose up --build

