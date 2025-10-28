# Script de inicialização e validação do DesafioBackend
# Execute: .\start.ps1

Write-Host "================================================" -ForegroundColor Cyan
Write-Host "   DESAFIOBACKEND - INICIALIZAÇÃO" -ForegroundColor Cyan
Write-Host "================================================" -ForegroundColor Cyan
Write-Host ""

# Verificar se o Docker está rodando
Write-Host "Verificando Docker..." -ForegroundColor Yellow
try {
    $dockerVersion = docker --version
    Write-Host "✓ Docker instalado: $dockerVersion" -ForegroundColor Green
} catch {
    Write-Host "✗ Docker não encontrado! Inicie o Docker Desktop." -ForegroundColor Red
    exit 1
}

# Verificar se os containers já estão rodando
Write-Host ""
Write-Host "Verificando containers..." -ForegroundColor Yellow
$containers = docker ps --format "{{.Names}}"
$rabbitmq = $containers | Select-String "rabbitmq"
$minio = $containers | Select-String "minio"
$elasticsearch = $containers | Select-String "elasticsearch"
$kibana = $containers | Select-String "kibana"

if ($rabbitmq -and $minio -and $elasticsearch -and $kibana) {
    Write-Host "✓ Todos os containers já estão rodando" -ForegroundColor Green
} else {
    Write-Host "Subindo containers Docker..." -ForegroundColor Yellow
    docker compose up -d
    
    Write-Host "Aguardando containers iniciarem (30 segundos)..." -ForegroundColor Yellow
    Start-Sleep -Seconds 30
    
    # Verificar se subiram
    $containers = docker ps --format "{{.Names}}"
    if ($containers | Select-String "rabbitmq") {
        Write-Host "✓ RabbitMQ iniciado" -ForegroundColor Green
    }
    if ($containers | Select-String "minio") {
        Write-Host "✓ MinIO iniciado" -ForegroundColor Green
    }
    if ($containers | Select-String "elasticsearch") {
        Write-Host "✓ Elasticsearch iniciado" -ForegroundColor Green
    }
    if ($containers | Select-String "kibana") {
        Write-Host "✓ Kibana iniciado" -ForegroundColor Green
    }
}

Write-Host ""
Write-Host "================================================" -ForegroundColor Cyan
Write-Host "   INFRAESTRUTURA PRONTA!" -ForegroundColor Cyan
Write-Host "================================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "📋 PRÓXIMOS PASSOS:" -ForegroundColor Yellow
Write-Host ""
Write-Host "1. Abra o Visual Studio e abra a solution DesafioBackend.sln" -ForegroundColor White
Write-Host "2. Configure múltiplos projetos de inicialização:" -ForegroundColor White
Write-Host "   - Clique direito na Solution → Properties" -ForegroundColor Gray
Write-Host "   - Selecione 'Multiple startup projects'" -ForegroundColor Gray
Write-Host "   - Configure: Web.API, ProducerService, ConsumerService" -ForegroundColor Gray
Write-Host "3. Pressione F5 para iniciar o debug" -ForegroundColor White
Write-Host ""
Write-Host "📊 URLs DISPONÍVEIS:" -ForegroundColor Yellow
Write-Host ""
Write-Host "  🐰 RabbitMQ Management: http://localhost:15672" -ForegroundColor White
Write-Host "     Usuário: guest / Senha: guest" -ForegroundColor Gray
Write-Host ""
Write-Host "  📦 MinIO Console: http://localhost:9001" -ForegroundColor White
Write-Host "     Usuário: minioadmin / Senha: minioadmin" -ForegroundColor Gray
Write-Host ""
Write-Host "  📈 Kibana: http://localhost:5601" -ForegroundColor White
Write-Host ""
Write-Host "  🔍 Elasticsearch: http://localhost:9200" -ForegroundColor White
Write-Host ""
Write-Host "🧪 TESTE:" -ForegroundColor Yellow
Write-Host ""
Write-Host "  Depois que os serviços iniciarem, execute:" -ForegroundColor White
Write-Host "  curl http://localhost:5000/api/Sync/estados" -ForegroundColor Cyan
Write-Host ""
Write-Host "================================================" -ForegroundColor Cyan

