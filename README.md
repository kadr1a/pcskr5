# Практическое занятие №6 — Интернет-магазин (Blazor WebAssembly)

Клиент-серверное приложение управления товарами по заданию дисциплины «Программирование корпоративных систем».

## Структура решения

| Проект | Роль |
|--------|------|
| **ProductStore.Client** | Blazor WebAssembly — UI, формы, темы |
| **ProductStore.Server** | ASP.NET Core Host — API, EF Core, SQLite |
| **ProductStore.Shared** | Общая модель `Product` |

## Реализованные требования

- API `ProductsController`: `GET/POST/PUT/DELETE` → `/api/products`
- Хранение данных в БД (SQLite + Entity Framework Core)
- Страница списка товаров, добавление, редактирование, удаление с подтверждением
- Переключатель светлой/тёмной темы (сохранение в `localStorage`)

---

## Запуск на Windows

### 1. Установить .NET 8 SDK

Скачать: https://dotnet.microsoft.com/download/dotnet/8.0

Проверка в **PowerShell** или **cmd**:

```powershell
dotnet --version
```

Должна отображаться версия **8.x** (или новее SDK с поддержкой `net8.0`).

### 2. Доверить HTTPS-сертификат разработки (один раз)

```powershell
dotnet dev-certs https --trust
```

Подтвердите запрос в диалоге Windows.

### 3. Перейти в папку проекта

```powershell
cd C:\путь\к\pcs6
```

(замените на каталог, куда вы скопировали папку `pcs6`)

### 4. Восстановить пакеты и собрать

```powershell
dotnet restore ProductStore.sln
dotnet build ProductStore.sln -c Release
```

### 5. Запустить приложение

Запускается **сервер** (он же хост для Blazor и API):

```powershell
dotnet run --project ProductStore.Server\ProductStore.Server.csproj
```

В консоли появятся адреса, например:

- `https://localhost:7142`
- `http://localhost:5142`

Откройте в браузере **https://localhost:7142** (рекомендуется).

---

## Остановка приложения

В том же окне терминала, где запущен `dotnet run`:

- нажмите **Ctrl + C**
- при запросе подтвердите остановку (**Y** + Enter)

---

## Проверка работоспособности

### В браузере

1. Откройте `https://localhost:7142`.
2. Убедитесь, что отображаются **3 тестовых товара** (Ноутбук, Мышь, Клавиатура).
3. **Добавление:** заполните форму сверху → «Добавить товар» → товар появится в таблице.
4. **Изменение:** «Изменить» у строки → отредактируйте → «Сохранить изменения».
5. **Удаление:** «Удалить» → подтвердите в диалоге → строка исчезнет.
6. **Тема:** кнопка «🌙 Тёмная» / «☀️ Светлая» в правом верхнем углу.

### Проверка API (PowerShell)

Пока приложение запущено:

```powershell
# Список товаров
Invoke-RestMethod -Uri "https://localhost:7142/api/products" -SkipCertificateCheck

# Добавить товар
$body = @{ name = "Наушники"; description = "Bluetooth"; price = 3990; stock = 8 } | ConvertTo-Json
Invoke-RestMethod -Uri "https://localhost:7142/api/products" -Method Post -Body $body -ContentType "application/json" -SkipCertificateCheck
```

> На Windows PowerShell 5.x флаг `-SkipCertificateCheck` может отсутствовать. Тогда откройте API в браузере:  
> `https://localhost:7142/api/products`  
> или используйте **PowerShell 7+**.

### База данных

После первого запуска в папке `ProductStore.Server` создаётся файл **`productstore.db`** (SQLite).

Чтобы начать с чистой БД: остановите приложение, удалите `productstore.db` и снова выполните `dotnet run`.

---

## Запуск через Visual Studio (опционально)

1. Откройте `ProductStore.sln`.
2. Установите **ProductStore.Server** как стартовый проект (ПКМ → «Назначить запускаемым проектом»).
3. Нажмите **F5**.

---

## Возможные проблемы на Windows

| Проблема | Решение |
|----------|---------|
| `dotnet` не найден | Установите .NET 8 SDK и перезапустите терминал |
| Ошибка HTTPS / сертификат | `dotnet dev-certs https --trust` |
| Порт занят | Закройте другой экземпляр или измените порты в `ProductStore.Server\Properties\launchSettings.json` |
| Пустая страница | Запускайте **Server**, не Client отдельно |

---

## Соответствие заданию PDF

- **BlazorClient** → `ProductStore.Client`
- **BlazorServer (Host)** → `ProductStore.Server`
- **EF Core** → `AppDbContext`, SQLite
- **ProductsController** → все четыре метода на маршруте `/api/products`
