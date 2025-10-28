@echo off
echo Stopping Production Environment...
docker-compose -f docker-compose.prod.yml down
echo Production services stopped.

