# Desafio Backend - Softplan

Sistema assíncrono para processar e armazenar estados brasileiros.

## O que é?

Três serviços que trabalham juntos:
- **Web.API**: Consulta estados da API oficial do IBGE (https://servicodados.ibge.gov.br)
- **ProducerService**: Busca estados na API e publica no RabbitMQ
- **ConsumerService**: Lê do RabbitMQ e salva no MinIO (S3)

## Por que essa arquitetura?

O desafio não especificava a origem dos dados dos estados. Criamos uma API que consulta a API oficial do IBGE para obter esses dados de forma confiável e atualizada.

A arquitetura usa DDD (Domain-Driven Design) com 3 camadas:
- **Domain**: Entidades e interfaces do negócio
- **Application**: Regras e lógica de negócio
- **Infrastructure**: Implementações técnicas (RabbitMQ, MinIO, etc.)

## Idempotência

O arquivo é nomeado usando o hash SHA-256 completo do conteúdo. Se o conteúdo é idêntico, o hash será o mesmo, então o MinIO sobrescreve o arquivo ou detecta que já existe, evitando duplicatas. Arquivos com conteúdo diferente terão hashes diferentes.

## Como rodar

### Development

```bash
run-dev.bat
```

Aguarde alguns segundos para os serviços iniciarem.

Para parar:
```bash
stop-dev.bat
```

### Production

```bash
run-prod.bat
```

Aguarde alguns segundos para os serviços iniciarem.

Para parar:
```bash
stop-prod.bat
```

## Testes

```bash
dotnet test DesafioBackend.sln
```

## O que foi usado?

- .NET 8.0
- RabbitMQ (filas de mensagens)
- MinIO (armazenamento S3)
- Elasticsearch e Kibana (logs)
- Docker for Windows

## Fluxo de dados

1. Producer busca estados na API do IBGE
2. Publica no RabbitMQ (`estados_to_process`)
3. Consumer processa a mensagem
4. Calcula hash SHA-256 para verificar duplicatas
5. Salva JSON no MinIO ou ignora se duplicado
6. Envia confirmação (`estados_processed`)

## Verificar arquivo no MinIO

1. Acesse o MinIO Console: http://localhost:9001
2. Login: minio / minio123
3. Clique no bucket `estados`
4. Visualize ou baixe o arquivo JSON


## Portas

- 5000: Web API
- 5672: RabbitMQ
- 15672: RabbitMQ Management (guest/guest)
- 9000: MinIO
- 9001: MinIO Console (minio/minio123)
- 9200: Elasticsearch
- 5601: Kibana
