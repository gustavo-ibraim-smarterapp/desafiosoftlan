# Script rápido para rodar no Docker

Write-Host ""
Write-Host "🚀 Iniciando DesafioBackend no Docker..." -ForegroundColor Cyan
Write-Host ""

# Parar containers existentes se houver
docker compose down 2>$null

Write-Host "📦 Construindo e iniciando containers..." -ForegroundColor Yellow
Write-Host "⏳ Isso pode levar 2-3 minutos..." -ForegroundColor Gray
Write-Host ""

# Build e up em background
docker compose up --build -d

Write-Host ""
Write-Host "⏳ Aguardando serviços iniciarem (60 segundos)..." -ForegroundColor Yellow
Start-Sleep -Seconds 60

Write-Host ""
Write-Host "✅ Serviços iniciados!" -ForegroundColor Green
Write-Host ""
Write-Host "📊 URLs disponíveis:" -ForegroundColor Cyan
Write-Host ""
Write-Host "   🌐 Web.API:           http://localhost:5000/api/Sync/estados" -ForegroundColor White
Write-Host "   ✅ Health Check:      http://localhost:5000/health" -ForegroundColor White
Write-Host "   🐰 RabbitMQ:          http://localhost:15672 (guest/guest)" -ForegroundColor White
Write-Host "   📦 MinIO Console:     http://localhost:9001 (minioadmin/minioadmin)" -ForegroundColor White
Write-Host "   📈 Kibana:             http://localhost:5601" -ForegroundColor White
Write-Host ""
Write-Host "🧪 Testando API..." -ForegroundColor Yellow
Write-Host ""

# Testar API
try {
    $response = Invoke-WebRequest -Uri "http://localhost:5000/health" -UseBasicParsing -TimeoutSec 5
    if ($response.StatusCode -eq 200) {
        Write-Host "✅ Web.API está respondendo!" -ForegroundColor Green
    }
} catch {
    Write-Host "⚠️  Web.API ainda não está pronto. Aguarde alguns segundos." -ForegroundColor Yellow
}

Write-Host ""
Write-Host "📋 Ver logs:" -ForegroundColor Cyan
Write-Host "   docker compose logs -f" -ForegroundColor Gray
Write-Host ""
Write-Host "📋 Verificar containers:" -ForegroundColor Cyan
Write-Host "   docker ps" -ForegroundColor Gray
Write-Host ""
Write-Host "📋 Parar tudo:" -ForegroundColor Cyan
Write-Host "   docker compose down" -ForegroundColor Gray
Write-Host ""
Write-Host "📖 Documentação completa: TESTAR_DOCKER.md" -ForegroundColor Cyan
Write-Host ""

