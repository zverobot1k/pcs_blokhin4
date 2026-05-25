# 🔌 API Documentation & Backend Integration

## Обзор

Текущее приложение TourGuide использует локальную БД (PostgreSQL) через Entity Framework Core.

Этот документ описывает, как можно взаимодействовать с данными и как потенциально можно создать REST API для приложения.

---

## 📊 Текущая архитектура (Local-first)

```
┌─────────────────┐
│  MAUI Client    │
├─────────────────┤
│  ViewModels     │
│  Services       │
├─────────────────┤
│  EF Core        │
├─────────────────┤
│  PostgreSQL     │
└─────────────────┘
```

**Преимущества**:
- Быстрая работа
- Работает офлайн
- Не требует сервера

**Недостатки**:
- Синхронизация между устройствами
- Масштабируемость

---

## 🚀 Опциональная архитектура с REST API

Если в будущем понадобится REST API, можно создать ASP.NET Core Web API:

```
┌─────────────────────────────────────────────────────────┐
│                    MAUI Clients                          │
│  (iOS, Android, Windows, macOS)                          │
└──────────────────────────┬──────────────────────────────┘
                           │
                    REST HTTP Calls
                           │
┌──────────────────────────▼──────────────────────────────┐
│          ASP.NET Core Web API Server                    │
├──────────────────────────────────────────────────────┤
│  Controllers (CitiesController, AttractionsController)  │
│  Services (CityService, AttractionService)             │
│  Models (City, Attraction)                              │
│  DbContext (TourGuideDbContext)                         │
├──────────────────────────────────────────────────────┤
│          PostgreSQL Database                          │
└─────────────────────────────────────────────────────┘
```

---

## 📝 Потенциальные REST API Endpoints

Если создавать Web API, endpoints будут:

### Cities Endpoints

```
GET    /api/cities              # Получить все города
GET    /api/cities/{id}         # Получить город по ID
GET    /api/cities/search?q=    # Поиск городов
POST   /api/cities              # Создать новый город (Admin)
PUT    /api/cities/{id}         # Обновить город (Admin)
DELETE /api/cities/{id}         # Удалить город (Admin)
```

### Attractions Endpoints

```
GET    /api/attractions                 # Получить все достопримечательности
GET    /api/attractions/{id}            # Получить по ID
GET    /api/cities/{cityId}/attractions # Получить все в городе
POST   /api/attractions                 # Создать (Admin)
PUT    /api/attractions/{id}            # Обновить (Admin)
DELETE /api/attractions/{id}            # Удалить (Admin)
```

### Примеры Responses

#### GET /api/cities
```json
{
  "status": "success",
  "data": [
    {
      "id": 1,
      "name": "Москва",
      "region": "Московская область",
      "population": 12678079,
      "shortDescription": "Столица России",
      "imageUrl": "https://...",
      "coatOfArmsUrl": "https://..."
    }
  ]
}
```

#### GET /api/attraction/1
```json
{
  "status": "success",
  "data": {
    "id": 1,
    "name": "Красная площадь",
    "history": "История...",
    "imageUrl": "https://...",
    "workingHours": "24/7",
    "ticketPrice": 0,
    "currency": "RUB",
    "cityId": 1
  }
}
```

---

## 💻 Пример: Создание REST API сервиса для MAUI клиента

### HttpClientService.cs

```csharp
using System.Text.Json;

namespace TourGuide.Services;

public class HttpClientService
{
    private readonly HttpClient _httpClient;
    private const string BaseUrl = "https://api.tourguide.com";

    public HttpClientService()
    {
        _httpClient = new HttpClient();
    }

    public async Task<List<City>> GetCitiesAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync($"{BaseUrl}/api/cities");
            response.EnsureSuccessStatusCode();
            
            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<ApiResponse<List<City>>>(content);
            
            return result?.Data ?? new List<City>();
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Error: {ex.Message}");
            return new List<City>();
        }
    }

    public async Task<City?> GetCityByIdAsync(int id)
    {
        try
        {
            var response = await _httpClient.GetAsync($"{BaseUrl}/api/cities/{id}");
            response.EnsureSuccessStatusCode();
            
            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<ApiResponse<City>>(content);
            
            return result?.Data;
        }
        catch
        {
            return null;
        }
    }
}

public class ApiResponse<T>
{
    public bool Success { get; set; }
    public T? Data { get; set; }
    public string? Message { get; set; }
}
```

---

## 🔄 Интеграция с текущим проектом

### Гибридный подход (Local + Cloud)

```csharp
public class HybridCityService : ICityService
{
    private readonly ICityService _localService;
    private readonly HttpClientService _remoteService;
    private readonly bool _isOnline;

    public async Task<IEnumerable<City>> GetAllCitiesAsync()
    {
        if (_isOnline)
        {
            return await _remoteService.GetCitiesAsync();
        }
        else
        {
            return await _localService.GetAllCitiesAsync();
        }
    }
}
```

---

## 🔐 Безопасность API

### Рекомендации для REST API:

```csharp
// JWT Authentication
[Authorize]
[ApiController]
[Route("api/[controller]")]
public class CitiesController : ControllerBase
{
    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> GetCities()
    {
        // Public endpoint
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> CreateCity(CreateCityDto dto)
    {
        // Только для админов
    }
}
```

---

## 📱 Миграция: Local → Remote API

### Шаг 1: Создать Web API проект
```bash
dotnet new webapi -n TourGuide.WebApi
```

### Шаг 2: Перенести Models и DbContext
```
TourGuide.WebApi/
├── Models/          # Скопировать City, Attraction
├── Data/            # Скопировать DbContext
├── Services/        # Скопировать Services
├── Controllers/     # Добавить API Controllers
└── Program.cs       # Конфигурация веб API
```

### Шаг 3: Обновить MAUI клиент
```csharp
// Заменить EF Core Service на HTTP Client Service
services.RemoveAll(typeof(ICityService));
services.AddScoped<HttpClientService>();
services.AddScoped<ICityService, RemoteCityService>();
```

---

## 📊 Сравнение: Local vs Remote

| Аспект | Local (текущий) | Remote (Web API) |
|--------|---|---|
| Скорость | ⚡ Очень быстро | 🌐 Зависит от сети |
| Офлайн | ✅ Работает | ❌ Не работает |
| Синхронизация | ❌ Нет | ✅ Да |
| Масштабируемость | ⚠️ Ограничена | ✅ Хорошая |
| Развертывание | 📱 Только клиент | 🖥️ Клиент + Сервер |
| Затраты | 💰 Низкие | 💰💰 Выше |

---

## 🎯 Рекомендация для будущего

**Текущая конфигурация достаточна для**:
- ✅ Мобильного приложения
- ✅ Локальной работы
- ✅ Демонстрации функционала

**Рассмотрите REST API когда**:
- 🌍 Нужна синхронизация между устройствами
- 👥 Много одновременных пользователей
- 📊 Большой объем данных
- 🔐 Нужна серверная аутентификация

---

## 🔗 Полезные ресурсы

- [ASP.NET Core Web API](https://learn.microsoft.com/en-us/aspnet/core/web-api/)
- [HttpClient в MAUI](https://learn.microsoft.com/en-us/dotnet/maui/networking/http)
- [Entity Framework Core](https://learn.microsoft.com/en-us/ef/core/)
- [RESTful API design](https://restfulapi.net/)

---

**Текущая версия приложения: 1.0.0 (Local-first)**

Для вопросов о интеграции с API, см. README.md
