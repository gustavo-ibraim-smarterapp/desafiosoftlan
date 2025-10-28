# Script para corrigir problemas com MinIO e Kibana

Write-Host "================================================" -ForegroundColor Cyan
Write-Host "   CORRIGINDO MINIO E KIBANA" -ForegroundColor Cyan
Write-Host "================================================" -ForegroundColor Cyan
Write-Host ""

# Função para verificar portas
function Test-Port {
    param($Port)
    try {
        $connection = Test-NetConnection -ComputerName localhost -Port $Port -InformationLevel Quiet -WarningAction SilentlyContinue
        return $connection
    } catch {
        return $false
    }
}

Write-Host "1. Parando containers..." -ForegroundColor Yellow
docker compose down
Write-Host "✓ Containers parados" -ForegroundColor Green

Write-Host ""
Write-Host "2. Removendo volumes antigos..." -ForegroundColor Yellow
docker volume rm desafiosoftplan_minio_data -ErrorAction SilentlyContinue
docker volume rm desafiosoftplan_elasticsearch_data -ErrorAction SilentlyContinue
Write-Host "✓ Volumes removidos" -ForegroundColor Green

Write-Host ""
Write-Host "3. Iniciando apenas infraestrutura..." -ForegroundColor Yellow
docker compose up -d rabbitmq minio elasticsearch

Write-Host ""
Write-Host "Aguardando MinIO..." -ForegroundColor Gray
Start-Sleep -Seconds 15

Write-Host ""
Write-Host "4. Verificando MinIO..." -ForegroundColor Yellow
$minioStatus = docker ps --filter "name=desafio_minio" --format "{{.Status}}"
if ($minioStatus -like "*Up*") {
    Write-Host "✓ MinIO está rodando" -ForegroundColor Green
} else {
    Write-Host "✗ MinIO não está rodando" -ForegroundColor Red
    docker logs desafio_minio --tail 20
}

Write-Host ""
Write-Host "Aguardando Elasticsearch..." -ForegroundColor Gray
Start-Sleep -Seconds 30

Write-Host ""
Write-Host "5. Verificando Elasticsearch..." -ForegroundColor Yellow
$esStatus = docker ps --filter "name=desafio_elasticsearch" --format "{{.Status}}"
if ($esStatus -like "*Up*") {
    Write-Host "✓ Elasticsearch está rodando" -ForegroundColor Green
    
    try {
        $health = Invoke-WebRequest -Uri "http://localhost:9200/_cluster/health" -UseBasicParsing -ErrorAction SilentlyContinue
        Write-Host "✓ Elasticsearch health check OK" -ForegroundColor Green
    } catch {
        Write-Host "✗ Elasticsearch não responde" -ForegroundColor Red
    }
} else {
    Write-Host "✗ Elasticsearch não está rodando" -ForegroundColor Red
    docker logs desafio_elasticsearch --tail 20
}

Write-Host ""
Write-Host "6. Iniciando Kibana..." -ForegroundColor Yellow
docker compose up -d kibana

Write-Host ""
Write-Host "Aguardando Kibana..." -ForegroundColor Gray
Start-Sleep -Seconds 30

Write-Host ""
Write-Host "7. Verificando Kibana..." -ForegroundColor Yellow
$kibanaStatus = docker ps --filter "name=desafio_kibana" --format "{{.Status}}"
if ($kibanaStatus -like "*Up*") {
    Write-Host "✓ Kibana está rodando" -ForegroundColor Green
} else {
    Write-Host "✗ Kibana não está rodando" -ForegroundColor Red
    docker logs desafio_kibana --tail 20
}

Write-Host ""
Write-Host "8. Configurando MinIO bucket..." -ForegroundColor Yellow
docker compose up -d minio-setup
Start-Sleep -Seconds 5

Write-Host ""
Write-Host "================================================" -ForegroundColor Cyan
Write-Host "   STATUS FINAL" -ForegroundColor Cyan
Write-Host "================================================" -ForegroundColor Cyan

Write-Host ""
Write-Host "MinIO Console: http://localhost:9001" -ForegroundColor Yellow
Write-Host "  Login: minio" -ForegroundColor Gray
Write-Host "  Senha: minio123" -ForegroundColor Gray

Write-Host ""
Write-Host "Kibana: http://localhost:5601" -ForegroundColor Yellow
Write-Host "  (Pode levar 1-2 minutos para inicializar)" -ForegroundColor Gray

Write-Host ""
Write-Host "Elasticsearch: http://localhost:9200" -ForegroundColor Yellow

Write-Host ""
Write-Host "Ver todos os containers:" -ForegroundColor Cyan
Write-Host "  docker compose ps" -ForegroundColor Gray

Write-Host ""
Write-Host "Ver logs:" -ForegroundColor Cyan
Write-Host "  docker logs desafio_minio -f" -ForegroundColor Gray
Write-Host "  docker logs desafio_kibana -f" -ForegroundColor Gray
Write-Host "  docker logs desafio_elasticsearch -f" -ForegroundColor Gray

