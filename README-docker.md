# ===============================================================================
# 1.ручная сборка образов postgresql, api, wasm
# создание образа postgres
docker pull postgres:16
docker image ls postgres

# создание образа API
docker build -f SpacecraftMaintenanceStation.API/Dockerfile -t spacecraft-api:dev .
docker image ls spacecraft-api

# запуск сервиса DB (Postgresql)
docker compose up -d db
# запуск сервиса API
docker compose up -d api
# проверка логов API
docker compose logs --tail 50 api
# Обращение к API
curl -i http://127.0.0.1:5110/api/bays

# ==============================================================================
# 2. автоматическая сборка образов postgresql, api, wasm - build в compose.yaml
docker compose config --quiet &&
docker compose down &&
docker image rm spacecraft-api:dev spacecraft-wasm:dev postgres:16 &&
docker compose up -d --build
