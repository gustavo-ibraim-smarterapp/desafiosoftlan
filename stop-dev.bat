@echo off
echo Stopping Development Environment...
docker-compose -f docker-compose.dev.yml down
echo Development services stopped.

