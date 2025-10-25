# QuestLog Backend - Быстрый старт

## Запуск бэкенда

### 1. Установка зависимостей
```bash
cd backend
dotnet restore
```

### 2. Сборка проекта
```bash
dotnet build
```

### 3. Запуск сервера
```bash
cd QuestLog.Api
dotnet run
```

Сервер запустится на `http://localhost:5000` (или другой порт, указанный в консоли).

## Тестирование API

### Создание пользователя (автоматически при первом запросе)

Все запросы требуют заголовок `x-device-id` с UUID. При первом запросе пользователь создается автоматически.

```bash
# Генерация UUID для тестирования
# Windows PowerShell:
[guid]::NewGuid()

# Или используйте фиксированный UUID для тестов:
# 550e8400-e29b-41d4-a716-446655440000
```

### Примеры запросов

#### 1. Получить профиль пользователя
```bash
curl -X GET http://localhost:5000/api/me `
  -H "x-device-id: 550e8400-e29b-41d4-a716-446655440000"
```

#### 2. Создать квест
```bash
curl -X POST http://localhost:5000/api/quests `
  -H "Content-Type: application/json" `
  -H "x-device-id: 550e8400-e29b-41d4-a716-446655440000" `
  -d '{
    \"title\": \"Написать код\",
    \"description\": \"Реализовать бэкенд для QuestLog\",
    \"status\": \"planned\",
    \"weight\": 5,
    \"tags\": [\"coding\", \"hackathon\"],
    \"dueDate\": \"2024-10-26T00:00:00Z\"
  }'
```

#### 3. Получить список квестов
```bash
# Все квесты
curl -X GET http://localhost:5000/api/quests `
  -H "x-device-id: 550e8400-e29b-41d4-a716-446655440000"

# Только активные
curl -X GET "http://localhost:5000/api/quests?status=planned" `
  -H "x-device-id: 550e8400-e29b-41d4-a716-446655440000"
```

#### 4. Завершить квест
```bash
curl -X POST http://localhost:5000/api/quests/{quest-id}/complete `
  -H "x-device-id: 550e8400-e29b-41d4-a716-446655440000"
```

Замените `{quest-id}` на ID квеста из предыдущего запроса.

#### 5. Получить статистику
```bash
curl -X GET http://localhost:5000/api/stats/summary `
  -H "x-device-id: 550e8400-e29b-41d4-a716-446655440000"
```

#### 6. Получить достижения
```bash
curl -X GET http://localhost:5000/api/achievements `
  -H "x-device-id: 550e8400-e29b-41d4-a716-446655440000"
```

## Механики игры

### Веса квестов и награды

| Вес | Название | XP  | Gold |
|-----|----------|-----|------|
| 1   | Trivial  | 10  | 5    |
| 2   | Easy     | 20  | 10   |
| 3   | Medium   | 30  | 15   |
| 5   | Hard     | 50  | 25   |
| 8   | Epic     | 80  | 40   |

**Бонус за день:** После выполнения 3+ квестов за день награды увеличиваются на 20%.

### Уровни

Формула: `level = floor(sqrt(xp / 100))`

Примеры:
- 100 XP = уровень 1
- 400 XP = уровень 2
- 900 XP = уровень 3
- 1600 XP = уровень 4

### Streak (серия)

- Увеличивается на 1 при выполнении хотя бы одного квеста в день
- Сбрасывается до 1 при пропуске дня
- Учитывается календарный день (UTC)

### Достижения

Автоматически разблокируются при выполнении условий:

- 🎯 **Первый квест** - выполните свой первый квест
- ⚡ **5 за день** - выполните 5 квестов за один день
- 🔥 **Стрик-7** - поддерживайте стрик 7 дней подряд
- 👑 **Эпик-мастер** - выполните 3 эпических квеста

## Структура данных

### CreateQuestDto
```json
{
  "title": "string (обязательно)",
  "description": "string (опционально)",
  "status": "planned|in_progress|done|archived",
  "weight": 1|2|3|5|8,
  "tags": ["string"],
  "dueDate": "ISO 8601 date (опционально)"
}
```

### UpdateQuestDto
```json
{
  "title": "string (опционально)",
  "description": "string (опционально)",
  "status": "planned|in_progress|done|archived (опционально)",
  "weight": 1|2|3|5|8 (опционально),
  "tags": ["string"] (опционально),
  "dueDate": "ISO 8601 date (опционально)"
}
```

## База данных

SQLite база данных создается автоматически в файле `questlog.db` в папке `QuestLog.Api`.

Для просмотра базы можно использовать:
- DB Browser for SQLite
- VS Code расширение SQLite Viewer
- Любой SQLite клиент

## Troubleshooting

### Ошибка: "Missing x-device-id header"
Добавьте заголовок `x-device-id` с UUID во все запросы.

### Ошибка: "The type or namespace name 'EntityFrameworkCore' does not exist"
Выполните `dotnet restore` в папке backend.

### Порт уже занят
Измените порт в `Properties/launchSettings.json` или используйте переменную окружения `ASPNETCORE_URLS`.

## Следующие шаги

1. Запустите фронтенд (см. `/frontend/README.md`)
2. Протестируйте интеграцию фронтенда с бэкендом
3. Создайте несколько квестов и выполните их
4. Проверьте начисление XP, Gold и достижений
