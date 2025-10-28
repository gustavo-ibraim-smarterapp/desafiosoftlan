#!/bin/bash
set -e

echo "🚀 Starting DesafioBackend..."

docker-compose up -d

echo "⏳ Waiting for services to be ready..."
sleep 10

echo "✅ Services started!"
echo ""
echo "📋 Service URLs:"
echo "  Web.API: http://localhost:5000"
echo "  RabbitMQ Management: http://localhost:15672 (guest/guest)"
echo "  MinIO Console: http://localhost:9001 (minio/minio123)"
echo "  Kibana: http://localhost:5601"


