# Pharmacy Project

Fullstack-проект аптечной системы, включающий серверную часть, веб-клиент, мобильное приложение и бот.

## Структура проекта

```
pharmacy-project-stepit/
├── src/
│   ├── Pharmacy.Api/          # Backend — ASP.NET Core Web API (.NET 8)
│   ├── pharmacy-web/          # Frontend — React + TypeScript (Vite)
│   ├── pharmacy-mobile/       # Mobile — (в разработке)
│   └── pharmacy-bot/          # Bot — (в разработке)
└── docker/
    └── docker-compose.yml     # PostgreSQL 16 + pgAdmin4
```

## Технологии

| Компонент | Стек |
|-----------|------|
| Backend | ASP.NET Core, C#, .NET 8 |
| Frontend | React, TypeScript, Vite |
| База данных | PostgreSQL 16 |
| Контейнеризация | Docker, Docker Compose |

## Быстрый старт

```bash
# 1. Запуск базы данных
cd docker && docker compose up -d

# 2. Запуск API
cd src/Pharmacy.Api && dotnet run

# 3. Запуск фронтенда
cd src/pharmacy-web && npm install && npm run dev
```

## Доступы (dev-окружение)

| Сервис | URL | Логин | Пароль |
|--------|-----|-------|--------|
| API | http://localhost:5000 | — | — |
| Frontend | http://localhost:5173 | — | — |
| pgAdmin | http://localhost:8080 | admin@admin.com | admin |
| PostgreSQL | localhost:5432 | admin | pharm_pass |
