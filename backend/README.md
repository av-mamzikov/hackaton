# QuestLog Backend

Backend для веб-сервиса **QuestLog** — «Жизнь как RPG-миссия».

## Архитектура

Проект следует принципам Clean Architecture с разделением на 4 слоя:

### 1. QuestLog.Domain
**Доменный слой** - содержит бизнес-логику и сущности без зависимостей от внешних библиотек.

```
QuestLog.Domain/
├── Entities/          # Доменные сущности (User, Quest, Achievement)
├── Enums/            # Перечисления (QuestStatus, QuestWeight)
└── Interfaces/       # Интерфейсы репозиториев
```

**Ответственность:**
- Сущности: `User`, `Quest`, `Achievement`
- Доменные методы (например, `Quest.Complete()`)
- Инварианты и бизнес-правила

### 2. QuestLog.Application
**Слой приложения** - содержит use-case логику и сервисы.

```
QuestLog.Application/
├── Services/         # Бизнес-сервисы (RewardService, StreakService, AchievementService)
├── DTOs/            # Data Transfer Objects для API
└── Interfaces/      # Интерфейсы сервисов
```

**Ответственность:**
- `RewardService` - расчет XP и Gold
- `StreakService` - управление daily streak
- `AchievementService` - проверка и выдача достижений
- Use-case логика без привязки к UI или БД

### 3. QuestLog.Infrastructure
**Инфраструктурный слой** - реализация работы с БД и внешними системами.

```
QuestLog.Infrastructure/
├── Data/            # DbContext и конфигурация EF Core
├── Repositories/    # Реализация репозиториев
└── Migrations/      # Миграции базы данных
```

**Ответственность:**
- SQLite + EF Core
- Реализация репозиториев
- Миграции БД
- Маппинг между сущностями и БД

### 4. QuestLog.Api
**API слой** - ASP.NET Minimal API endpoints.

```
QuestLog.Api/
├── Endpoints/       # Группы эндпоинтов (QuestEndpoints, UserEndpoints, etc.)
├── Middleware/      # Middleware (DeviceIdMiddleware для псевдо-аутентификации)
└── Program.cs       # Точка входа и конфигурация
```

**Ответственность:**
- Minimal API эндпоинты
- Middleware для `x-device-id` аутентификации
- Конфигурация DI и pipeline

## Зависимости между проектами

```
QuestLog.Api
    ├── QuestLog.Application
    │       └── QuestLog.Domain
    └── QuestLog.Infrastructure
            ├── QuestLog.Application
            └── QuestLog.Domain
```

## API Endpoints

Префикс: `/api`  
Аутентификация: заголовок `x-device-id` (UUID)

- `GET /api/me` - профиль пользователя и прогресс
- `GET /api/quests` - список квестов с фильтрами
- `POST /api/quests` - создать квест
- `PATCH /api/quests/{id}` - обновить квест
- `POST /api/quests/{id}/complete` - завершить квест (идемпотентно)
- `DELETE /api/quests/{id}` - удалить квест (мягкое удаление)
- `GET /api/stats/summary` - статистика по дням/тегам/весу
- `GET /api/achievements` - список достижений
- `POST /api/achievements/recheck` - переоценка условий достижений

## Доменные параметры

- **Статусы квеста:** `planned`, `in_progress`, `done`, `archived`
- **Вес квеста:** `1`, `2`, `3`, `5`, `8` (Fibonacci)
- **Награды:** XP и Gold за выполнение
- **Daily Streak:** увеличивается при выполнении ≥1 квеста в день
- **Достижения:** автоматически присваиваются по правилам

## Запуск

```bash
# Восстановить зависимости
dotnet restore

# Применить миграции (после их создания)
dotnet ef database update --project QuestLog.Infrastructure --startup-project QuestLog.Api

# Запустить API
dotnet run --project QuestLog.Api
```

## Технологии

- **.NET 8** (или выше)
- **ASP.NET Core Minimal API**
- **Entity Framework Core**
- **SQLite** - локальная БД
- **Clean Architecture** - разделение ответственности

## Ключевые принципы

1. **Идемпотентность** - `POST /quests/{id}/complete` можно вызывать многократно
2. **Мягкое удаление** - квесты помечаются как удаленные, но не стираются
3. **Разделение ответственности** - DTO ≠ доменные сущности
4. **Бизнес-логика в сервисах** - не в контроллерах/эндпоинтах
