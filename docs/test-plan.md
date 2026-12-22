# План тестирования — TourApi (АС Туристическое агентство)

## 1. Область тестирования
- Сущности: Client, Tour, Employee, Request, ActionHistory.
- Эндпоинты: CRUD для client/tour/employee/request, бизнес-операция `POST /api/requests/{id}/status`, отчёты `/api/reports/*`, авторизация `/api/auth/login`, `/api/auth/me`.
- Роли: `администратор`, `менеджер`.

## 2. Таблица тест-кейсов

| ID | Тип | Сущность / Эндпоинт | Сценарий | Входные данные | Ожидаемый результат | Статус |
|---|---|---|---|---|---|---|
| T-01 | Unit | ClientValidator | Валидный телефон | phone = "+79001234567" | valid = true | Pass |
| T-02 | Unit | ClientValidator | Пустое ФИО | fullName = "" | valid = false | Pass |
| T-03 | Unit | TourValidator | endDate <= startDate | start=2026-12-20, end=2026-12-19 | valid = false | Pass |
| T-04 | Unit | TourValidator | endDate > startDate | start=2026-12-20, end=2026-12-30 | valid = true | Pass |
| T-05 | Unit | RequestStatusValidator | Недопустимый статус | status = "отменена" | valid = false | Pass |
| T-06 | Unit | RequestStatusValidator | Допустимый статус | status = "забронирована" | valid = true | Pass |
| T-07 | Unit | ReportCalculator | Средняя цена при пустом списке | [] | 0 | Pass |
| T-08 | Unit | ReportCalculator | Макс. цена | [100, 500, 250] | 500 | Pass |
| T-09 | API | POST /api/clients | Создание (менеджер) | Валидный JSON + JWT менеджера | 201 Created, clientId > 0 | Pass |
| T-10 | API | POST /api/clients | Ошибка валидации | phone="", fullName="" | 400 Bad Request | Pass |
| T-11 | API | POST /api/clients | Без авторизации | Без токена | 401 Unauthorized | Pass |
| T-12 | API | DELETE /api/clients/{id} | Чужая роль (менеджер) | JWT менеджера | 403 Forbidden | Pass |
| T-13 | API | GET /api/clients/99999 | Несуществующая запись | id=99999 + JWT | 404 Not Found | Pass |
| T-14 | API | GET /api/reports/avg-tour-price | Статистика | 2 тура с ценами 100, 200 | 200; avg=150 | Pass |
| T-15 | API | POST /api/auth/login | Неверный пароль | login="admin_01", password="wrong" | 401 Unauthorized | Pass |
| T-16 | API | GET /api/auth/me | С токеном | JWT администратора | 200; role="администратор" | Pass |