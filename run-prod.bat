@echo off
echo Starting Production Environment...
docker-compose -f docker-compose.prod.yml up -d --build
echo.
echo Production services started.
echo Access services at:
echo   Web API: http://localhost:5000
echo   RabbitMQ: http://localhost:15672
echo   MinIO: http://localhost:9001
echo   Kibana: http://localhost:5601
echo.
docker-compose -f docker-compose.prod.yml ps

