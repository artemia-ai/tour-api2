# Спецификация API — tour-api (АС Туристическое агентство)

## 1 Общие сведения об API
| Параметр | Значение |
|---|---|
| Наименование системы | АС Туристическое агентство (tour-api) |
| Базовый URL / Формат | `/api`; `application/json` (ошибка — `application/problem+json`) |
| Схема авторизации | JWT Bearer (`Authorization: Bearer <token>`) |
| Роли пользователей | `admin` (администратор), `manager` (менеджер) |
| Обоснование исключений | Для `action_history` (журнал действий) операции `POST/PUT/DELETE` не предусмотрены — запись ведётся автоматически триггерами БД (`trg_request_insert/update/delete`), доступно только чтение (`GET`). Для `request` операция `DELETE` обоснована каскадным удалением (см. `ON DELETE CASCADE`), но сохранена для администратора; `PUT` ограничен сменой `status` и `total_price`. |

## Таблица А.1 — Реестр эндпоинтов API
| No | Группа | Метод | URL | Назначение | Роль | Коды |
|---|---|---|---|---|---|---|
| 1 | Auth | POST | `/api/auth/login` | Вход и выдача JWT | Все | 200, 400, 401 |
| 2 | CRUD | GET | `/api/clients` | Список клиентов (search, page, pageSize) | manager, admin | 200, 401 |
| 3 | CRUD | GET | `/api/clients/{id}` | Карточка клиента по ID | manager, admin | 200, 401, 404 |
| 4 | CRUD | POST | `/api/clients` | Создание клиента | manager, admin | 201, 400, 409 |
| 5 | CRUD | PUT | `/api/clients/{id}` | Обновление клиента | manager, admin | 200, 400, 404 |
| 6 | CRUD | DELETE | `/api/clients/{id}` | Удаление клиента (каскадно удаляет заявки) | admin | 204, 404 |
| 7 | CRUD | GET | `/api/tours` | Список туров (destination, from, to, page) | manager, admin | 200, 401 |
| 8 | CRUD | GET | `/api/tours/{id}` | Карточка тура по ID | manager, admin | 200, 401, 404 |
| 9 | CRUD | POST | `/api/tours` | Создание тура | admin | 201, 400, 409 |
| 10 | CRUD | PUT | `/api/tours/{id}` | Обновление тура | admin | 200, 400, 404 |
| 11 | CRUD | DELETE | `/api/tours/{id}` | Удаление тура | admin | 204, 404 |
| 12 | CRUD | GET | `/api/employees` | Список сотрудников | admin | 200, 401, 403 |
| 13 | CRUD | GET | `/api/employees/{id}` | Карточка сотрудника | admin | 200, 401, 403, 404 |
| 14 | CRUD | POST | `/api/employees` | Создание сотрудника | admin | 201, 400, 409 |
| 15 | CRUD | PUT | `/api/employees/{id}` | Обновление сотрудника | admin | 200, 400, 404 |
| 16 | CRUD | DELETE | `/api/employees/{id}` | Удаление сотрудника (если нет заявок) | admin | 204, 404, 409 |
| 17 | CRUD | GET | `/api/requests` | Список заявок (status, clientId, employeeId, from, to, page) | manager, admin | 200, 401 |
| 18 | CRUD | GET | `/api/requests/{id}` | Карточка заявки по ID | manager, admin | 200, 401, 404 |
| 19 | CRUD | POST | `/api/requests` | Создание заявки (генерация номера) | manager, admin | 201, 400, 409 |
| 20 | CRUD | PUT | `/api/requests/{id}` | Изменение статуса/суммы заявки | manager, admin | 200, 400, 404 |
| 21 | CRUD | DELETE | `/api/requests/{id}` | Удаление заявки | admin | 204, 404 |
| 22 | Бизнес | POST | `/api/requests/{id}/status` | Смена статуса заявки (бизнес-операция) | manager, admin | 200, 400, 404, 409 |
| 23 | Журнал | GET | `/api/action-history` | Просмотр журнала действий (только чтение) | admin | 200, 401, 403 |
| 24 | Отчёт 1 | GET | `/api/reports/client-requests` | Кол-во заявок по клиентам (COUNT) | manager, admin | 200, 400 |
| 25 | Отчёт 2 | GET | `/api/reports/employee-sales` | Сумма продаж по сотрудникам (SUM) | manager, admin | 200, 400 |
| 26 | Отчёт 3 | GET | `/api/reports/avg-tour-price` | Средняя цена туров по направлениям (AVG) | manager, admin | 200, 400 |
| 27 | Отчёт 4 | GET | `/api/reports/max-request-employee` | Макс. чек по сотруднику (MAX) | manager, admin | 200, 400 |

## 2 Описание контракта эндпоинта

### POST /api/auth/login — Вход и выдача JWT (Роли: Все)
- Поля запроса:
  * `login` (string, обязательно, 3-50 симв.) — логин сотрудника;
  * `password` (string, обязательно, 6-100 симв.) — пароль.
- Request JSON: `{ "login": "admin", "password": "secret123" }`
- Response 200: `{ "token": "eyJhbGciOi...", "employeeId": 1, "fullName": "Иванов И.И.", "role": "администратор" }`
- Ошибки: 400 (валидация), 401 (неверный логин/пароль).

### GET /api/clients — Список клиентов (Роли: manager, admin)
- Query: `page` (int, 1), `pageSize` (int, 20), `search` (string?) — по ФИО/телефону/email.
- Response 200: `{ "items": [ { "clientId": 1, "phone": "+79001234567", "fullName": "Петров П.П.", "email": "petrov@mail.ru", "createdAt": "2026-12-01T10:00:00" } ], "total": 1, "page": 1, "pageSize": 20 }`
- Ошибки: 400, 401.

### GET /api/clients/{id} — Карточка клиента (Роли: manager, admin)
- Path: `{id: int}`
- Response 200: `{ "clientId": 1, "phone": "+79001234567", "fullName": "Петров П.П.", "email": "petrov@mail.ru", "createdAt": "2026-12-01T10:00:00" }`
- Ошибки: 401, 404.

### POST /api/clients — Создание клиента (Роли: manager, admin)
- Поля запроса:
  * `phone` (string, обязательно, до 20 симв., уникальный);
  * `fullName` (string, обязательно, 2-150 симв.);
  * `email` (string?, до 100 симв.).
- Request JSON: `{ "phone": "+79001234567", "fullName": "Петров П.П.", "email": "petrov@mail.ru" }`
- Response 201: `{ "clientId": 1, "phone": "+79001234567", "fullName": "Петров П.П.", "email": "petrov@mail.ru", "createdAt": "..." }`
- Ошибки: 400, 401, 409 (дубликат телефона).

### PUT /api/clients/{id} — Обновление клиента (Роли: manager, admin)
- Path: `{id: int}`
- Поля запроса: те же, что в POST.
- Response 200: обновлённый объект.
- Ошибки: 400, 401, 404, 409.

### DELETE /api/clients/{id} — Удаление клиента (Роли: admin)
- Path: `{id: int}`
- Response 204 (без тела).
- Ошибки: 401, 403, 404.

### GET /api/tours — Список туров (Роли: manager, admin)
- Query: `page`, `pageSize`, `destination` (string?), `from` (date?), `to` (date?).
- Response 200: `{ "items": [ { "tourId": 1, "tourCode": "TUR-001", "destination": "Турция", "description": "...", "price": 45000.00, "startDate": "2026-12-20", "endDate": "2026-12-30" } ], "total": 1, "page": 1, "pageSize": 20 }`
- Ошибки: 400 (from > to), 401.

### GET /api/tours/{id} — Карточка тура (Роли: manager, admin)
- Path: `{id: int}`
- Response 200: объект тура.
- Ошибки: 401, 404.

### POST /api/tours — Создание тура (Роли: admin)
- Поля запроса:
  * `tourCode` (string, обязательно, до 20, уникальный);
  * `destination` (string, обязательно, до 100);
  * `description` (string, обязательно);
  * `price` (decimal, обязательно, > 0);
  * `startDate` (date, обязательно);
  * `endDate` (date, обязательно, > startDate).
- Request JSON: `{ "tourCode": "TUR-001", "destination": "Турция", "description": "Описание", "price": 45000.00, "startDate": "2026-12-20", "endDate": "2026-12-30" }`
- Response 201: объект тура с `tourId`.
- Ошибки: 400, 401, 403, 409 (дубликат кода).

### PUT /api/tours/{id} — Обновление тура (Роли: admin)
- Path: `{id}`, поля как в POST.
- Response 200: обновлённый тур.
- Ошибки: 400, 401, 403, 404.

### DELETE /api/tours/{id} — Удаление тура (Роли: admin)
- Response 204.
- Ошибки: 401, 403, 404.

### GET /api/employees — Список сотрудников (Роли: admin)
- Query: `page`, `pageSize`, `search`.
- Response 200: массив без `passwordHash`.
- Ошибки: 401, 403.

### GET /api/employees/{id} — Карточка сотрудника (Роли: admin)
- Response 200: `{ "employeeId": 1, "login": "admin", "fullName": "Иванов И.И.", "role": "администратор" }`
- Ошибки: 401, 403, 404.

### POST /api/employees — Создание сотрудника (Роли: admin)
- Поля запроса: `login` (string, обяз., уник.), `password` (string, обяз., ≥6), `fullName` (string, обяз.), `role` (enum: `администратор`|`менеджер`).
- Response 201: объект без `passwordHash`.
- Ошибки: 400, 401, 403, 409.

### PUT /api/employees/{id} — Обновление сотрудника (Роли: admin)
- Path: `{id}`, поля как в POST (пароль можно не менять).
- Response 200.
- Ошибки: 400, 401, 403, 404.

### DELETE /api/employees/{id} — Удаление сотрудника (Роли: admin)
- Response 204.
- Ошибки: 401, 403, 404, 409 (есть связанные заявки — `ON DELETE RESTRICT`).

### GET /api/requests — Список заявок (Роли: manager, admin)
- Query: `page`, `pageSize`, `status` (`новая|в работе|забронирована|отказ`), `clientId`, `employeeId`, `from`, `to`.
- Response 200: массив заявок с пагинацией.
- Ошибки: 400, 401.

### GET /api/requests/{id} — Карточка заявки (Роли: manager, admin)
- Response 200: объект заявки.
- Ошибки: 401, 404.

### POST /api/requests — Создание заявки (Роли: manager, admin)
- Поля запроса:
  * `clientId` (int, обяз., > 0);
  * `tourId` (int, обяз., > 0);
  * `employeeId` (int, обяз., > 0);
  * `status` (enum, обяз., по умолчанию `новая`);
  * `totalPrice` (decimal, обяз., > 0).
- Примечание: `requestNumber` генерируется автоматически (`fn_generate_new_request_id` / `REQ-00000001`).
- Request JSON: `{ "clientId": 1, "tourId": 1, "employeeId": 1, "status": "новая", "totalPrice": 45000.00 }`
- Response 201: `{ "requestId": 1, "requestNumber": "REQ-00000001", ... }`
- Ошибки: 400, 401, 404 (клиент/тур/сотрудник), 409.

### PUT /api/requests/{id} — Изменение статуса/суммы (Роли: manager, admin)
- Path: `{id}`
- Поля запроса: `status`, `totalPrice`.
- Response 200.
- Ошибки: 400, 401, 404.

### DELETE /api/requests/{id} — Удаление заявки (Роли: admin)
- Response 204. Триггер `trg_request_delete` пишет запись в `action_history`.
- Ошибки: 401, 403, 404.

### POST /api/requests/{id}/status — Бизнес-операция смены статуса (Роли: manager, admin)
- Path: `{id}`
- Поля запроса: `status` (enum: `новая|в работе|забронирована|отказ`).
- Request JSON: `{ "status": "забронирована" }`
- Response 200: обновлённая заявка.
- Ошибки: 400 (недопустимый переход), 401, 404, 409.

### GET /api/action-history — Журнал действий (Роли: admin)
- Query: `page`, `pageSize`, `actionType` (`insert|update|delete`), `tableName`, `from`, `to`.
- Response 200: `{ "items": [ { "historyId": 1, "actionUuid": "...", "requestId": 1, "actionType": "insert", "tableName": "request", "actionDate": "...", "oldValue": null, "newValue": "Создана заявка..." } ], "total": 1 }`
- Ошибки: 401, 403.

### GET /api/reports/client-requests — Кол-во заявок по клиентам (Роли: manager, admin)
- Основано на `view_client_request_count`.
- Query: `from` (date?), `to` (date?).
- Response 200: `[ { "clientId": 1, "clientName": "Петров П.П.", "phone": "+79001234567", "totalRequests": 3 } ]`
- Ошибки: 400, 401.

### GET /api/reports/employee-sales — Сумма продаж по сотрудникам (Роли: manager, admin)
- Основано на `view_employee_total_sales`.
- Query: `from`, `to`.
- Response 200: `[ { "employeeId": 1, "employeeName": "Иванов И.И.", "totalSalesAmount": 120000.00 } ]`
- Ошибки: 400, 401.

### GET /api/reports/avg-tour-price — Средняя цена туров по направлениям (Роли: manager, admin)
- Основано на `view_avg_tour_price_by_destination`.
- Response 200: `[ { "destination": "Турция", "totalTours": 5, "averagePrice": 43000.00, "averagePriceRounded": 43000.00 } ]`
- Ошибки: 401.

### GET /api/reports/max-request-employee — Макс. чек по сотруднику (Роли: manager, admin)
- Основано на `view_max_request_per_employee`.
- Response 200: `[ { "employeeId": 1, "employeeName": "Иванов И.И.", "maxRequestPrice": 80000.00 } ]`
- Ошибки: 401.