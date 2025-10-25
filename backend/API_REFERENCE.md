# QuestLog API Reference

Base URL: `http://localhost:5175/api`

**Аутентификация:** Все запросы требуют заголовок `x-device-id` с UUID устройства.

## User Endpoints

### GET /api/me
Получить профиль текущего пользователя.

**Response 200:**
```json
{
  "id": "uuid",
  "xpTotal": 150,
  "goldTotal": 75,
  "dailyStreak": 3,
  "currentLevel": 1,
  "xpProgressInCurrentLevel": 50,
  "xpRequiredForNextLevel": 250
}
```

## Quest Endpoints

### GET /api/quests
Получить список квестов с фильтрами.

**Query Parameters:**
- `status` (optional): `planned`, `in_progress`, `done`, `archived`, `all`
- `tag` (optional): фильтр по тегу

**Response 200:**
```json
[
  {
    "id": "uuid",
    "title": "Написать код",
    "description": "Реализовать бэкенд",
    "status": "planned",
    "weight": 5,
    "tags": ["coding", "hackathon"],
    "dueDate": "2024-10-26T00:00:00Z",
    "completedAt": null,
    "createdAt": "2024-10-25T10:00:00Z"
  }
]
```

### POST /api/quests
Создать новый квест.

**Request Body:**
```json
{
  "title": "Написать код",
  "description": "Реализовать бэкенд",
  "status": "planned",
  "weight": 5,
  "tags": ["coding", "hackathon"],
  "dueDate": "2024-10-26T00:00:00Z"
}
```

**Response 201:**
```json
{
  "id": "uuid",
  "title": "Написать код",
  "description": "Реализовать бэкенд",
  "status": "planned",
  "weight": 5,
  "tags": ["coding", "hackathon"],
  "dueDate": "2024-10-26T00:00:00Z",
  "completedAt": null,
  "createdAt": "2024-10-25T10:00:00Z"
}
```

### PATCH /api/quests/{id}
Обновить квест (частичное обновление).

**Request Body (все поля опциональны):**
```json
{
  "title": "Новое название",
  "description": "Новое описание",
  "status": "in_progress",
  "weight": 3,
  "tags": ["updated"],
  "dueDate": "2024-10-27T00:00:00Z"
}
```

**Response 200:** Обновленный квест
**Response 404:** Квест не найден

### POST /api/quests/{id}/complete
Завершить квест (идемпотентная операция).

**Response 200:**
```json
{
  "quest": {
    "id": "uuid",
    "title": "Написать код",
    "status": "done",
    "completedAt": "2024-10-25T15:30:00Z",
    ...
  },
  "userProfile": {
    "id": "uuid",
    "xpTotal": 180,
    "goldTotal": 90,
    "dailyStreak": 3,
    "currentLevel": 1,
    ...
  },
  "xpEarned": 50,
  "goldEarned": 25,
  "newAchievements": [
    {
      "id": "uuid",
      "code": "FIRST_QUEST",
      "name": "Первый квест",
      "description": "Выполните свой первый квест",
      "icon": "🎯",
      "unlockedAt": "2024-10-25T15:30:00Z"
    }
  ]
}
```

**Response 404:** Квест не найден или уже завершен

### DELETE /api/quests/{id}
Удалить квест (мягкое удаление).

**Response 204:** Успешно удалено
**Response 404:** Квест не найден

## Stats Endpoints

### GET /api/stats/summary
Получить статистику за период.

**Query Parameters:**
- `from` (optional): начальная дата (ISO 8601)
- `to` (optional): конечная дата (ISO 8601)

По умолчанию: последние 30 дней

**Response 200:**
```json
{
  "dailyStats": [
    {
      "date": "2024-10-25T00:00:00Z",
      "questsCompleted": 3,
      "xpEarned": 100,
      "goldEarned": 50
    }
  ],
  "questsByTag": {
    "coding": 5,
    "hackathon": 3,
    "learning": 2
  },
  "questsByWeight": {
    "1": 2,
    "2": 3,
    "3": 5,
    "5": 2,
    "8": 1
  }
}
```

## Achievement Endpoints

### GET /api/achievements
Получить список всех достижений с информацией о разблокировке.

**Response 200:**
```json
[
  {
    "id": "uuid",
    "code": "FIRST_QUEST",
    "name": "Первый квест",
    "description": "Выполните свой первый квест",
    "icon": "🎯",
    "unlockedAt": "2024-10-25T15:30:00Z"
  },
  {
    "id": "uuid",
    "code": "FIVE_PER_DAY",
    "name": "5 за день",
    "description": "Выполните 5 квестов за один день",
    "icon": "⚡",
    "unlockedAt": null
  }
]
```

**Note:** `unlockedAt` будет `null` для незаблокированных достижений.

### POST /api/achievements/recheck
Переоценить условия достижений (опционально).

**Response 200:**
```json
{
  "newAchievements": [
    {
      "id": "uuid",
      "code": "STREAK_7",
      "name": "Стрик-7",
      "description": "Поддерживайте стрик 7 дней подряд",
      "icon": "🔥",
      "unlockedAt": "2024-10-25T15:30:00Z"
    }
  ]
}
```

## Data Models

### Quest Status
- `planned` - запланирован
- `in_progress` - в процессе
- `done` - выполнен
- `archived` - архивирован

### Quest Weight
- `1` - Trivial (10 XP, 5 Gold)
- `2` - Easy (20 XP, 10 Gold)
- `3` - Medium (30 XP, 15 Gold)
- `5` - Hard (50 XP, 25 Gold)
- `8` - Epic (80 XP, 40 Gold)

### Achievement Codes
- `FIRST_QUEST` - Первый квест
- `FIVE_PER_DAY` - 5 за день
- `STREAK_7` - Стрик-7
- `EPIC_MASTER` - Эпик-мастер

## Error Responses

### 401 Unauthorized
```json
{
  "error": "Missing x-device-id header"
}
```

### 404 Not Found
```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.5",
  "title": "Not Found",
  "status": 404
}
```

## Game Mechanics

### Rewards Calculation
1. Базовая награда зависит от веса квеста
2. После 3+ квестов за день: +20% бонус к XP и Gold
3. Награды начисляются при завершении квеста

### Level Progression
- Формула: `level = floor(sqrt(xp / 100))`
- Уровень 1: 100 XP
- Уровень 2: 400 XP
- Уровень 3: 900 XP
- Уровень 4: 1600 XP

### Daily Streak
- Увеличивается на 1 при выполнении ≥1 квеста в день
- Сбрасывается до 1 при пропуске дня
- Учитывается календарный день (UTC)

### Achievements
Разблокируются автоматически при выполнении условий:
- **Первый квест**: выполнить 1 квест
- **5 за день**: выполнить 5 квестов за один день
- **Стрик-7**: достичь streak = 7
- **Эпик-мастер**: выполнить 3 эпических квеста

## Integration Notes

### Device ID
- Генерируйте UUID на клиенте при первом запуске
- Сохраняйте в localStorage
- Передавайте в каждом запросе через заголовок `x-device-id`

### Idempotency
- `POST /quests/{id}/complete` идемпотентен
- Повторный вызов вернет тот же результат без изменений

### Soft Delete
- Удаленные квесты не возвращаются в списках
- Физически остаются в БД для истории

### CORS
- Настроен для всех origin в dev режиме
- Для production настройте конкретные домены

## Example Integration (JavaScript)

```javascript
const API_BASE = 'http://localhost:5175/api';
const DEVICE_ID = localStorage.getItem('deviceId') || generateUUID();

// Save device ID
localStorage.setItem('deviceId', DEVICE_ID);

// Helper function
async function apiCall(endpoint, options = {}) {
  const response = await fetch(`${API_BASE}${endpoint}`, {
    ...options,
    headers: {
      'Content-Type': 'application/json',
      'x-device-id': DEVICE_ID,
      ...options.headers,
    },
  });
  return response.json();
}

// Get user profile
const profile = await apiCall('/me');

// Create quest
const quest = await apiCall('/quests', {
  method: 'POST',
  body: JSON.stringify({
    title: 'My Quest',
    status: 'planned',
    weight: 3,
    tags: ['work'],
  }),
});

// Complete quest
const result = await apiCall(`/quests/${quest.id}/complete`, {
  method: 'POST',
});

console.log('XP earned:', result.xpEarned);
console.log('New achievements:', result.newAchievements);
```
