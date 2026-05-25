# 🗂️ Структура файлов TourGuide

## Полный список всех файлов проекта

```
TourGuide/
│
├── 📄 Файлы конфигурации
│   ├── TourGuide.csproj              # ..NET проекта с зависимостями
│   ├── appsettings.json              # Параметры подключения БД
│   ├── Program.cs                    # Точка входа приложения
│   ├── MauiProgram.cs                # Конфигурация MAUI и DI
│   └── .gitignore                    # Исключение файлов из Git
│
├── 📲 XAML приложение
│   ├── App.xaml                      # Главное приложение
│   ├── App.xaml.cs                   # Code-behind для App
│   ├── AppShell.xaml                 # Навигация приложения
│   └── AppShell.xaml.cs              # Code-behind для AppShell
│
├── 🎨 Views (Пользовательский интерфейс)
│   ├── Views/
│   │   ├── CitiesPage.xaml           # Список городов
│   │   ├── CitiesPage.xaml.cs        # Code-behind для CitiesPage
│   │   ├── CityDetailPage.xaml       # Деталь города
│   │   ├── CityDetailPage.xaml.cs    # Code-behind для CityDetailPage
│   │   ├── AttractionDetailPage.xaml # Деталь достопримечательности
│   │   └── AttractionDetailPage.xaml.cs # Code-behind для AttractionDetailPage
│
├── 🏗️ ViewModels (MVVM логика)
│   ├── ViewModels/
│   │   ├── CitiesViewModel.cs        # ViewModel для списка городов
│   │   ├── CityDetailViewModel.cs    # ViewModel для деталей города
│   │   └── AttractionDetailViewModel.cs # ViewModel для деталей достопримечательности
│
├── 🔄 Services (Бизнес-логика)
│   ├── Services/
│   │   ├── ICityService.cs           # Интерфейс сервиса городов
│   │   ├── CityService.cs            # Сервис городов
│   │   ├── IAttractionService.cs     # Интерфейс сервиса достопримечательностей
│   │   └── AttractionService.cs      # Сервис достопримечательностей
│
├── 🗄️ Data (Слой доступа к данным)
│   ├── Data/
│   │   └── TourGuideDbContext.cs     # Entity Framework DbContext
│
├── 📦 Models (Сущности данных)
│   ├── Models/
│   │   ├── City.cs                   # Модель города
│   │   └── Attraction.cs             # Модель достопримечательности
│
├── 🎯 Converters (Конвертеры для XAML)
│   ├── Converters/
│   │   └── ValueConverters.cs        # NotNullOrEmptyConverter, InverseBoolConverter
│
├── 📱 Resources (Ресурсы приложения)
│   ├── Resources/
│   │   ├── Images/                   # Папка для изображений приложения
│   │   ├── Fonts/                    # (Опционально) Кастомные шрифты
│   │   └── Styles/                   # (Опционально) Глобальные стили
│
├── 📚 Документация
│   ├── README.md                     # Основная документация проекта
│   ├── QUICK_START.md                # Руководство быстрого старта
│   ├── IMPLEMENTATION_GUIDE.md       # Подробное описание реализации
│   └── PROJECT_STRUCTURE.md          # Этот файл
│
├── 🔧 Скрипты
│   └── setup-postgres.sh             # Скрипт инициализации PostgreSQL
│
└── 🔐 Конфиденциальные файлы (в .gitignore)
    ├── bin/                          # Скомпилированные файлы
    ├── obj/                          # Промежуточные файлы компиляции
    ├── .vs/                          # Кэш Visual Studio
    └── .vscode/                      # Настройки VS Code
```

---

## 📊 Количество файлов по категориям

| Категория | Количество | Назначение |
|-----------|-----------|-----------|
| XAML Views | 6 | Пользовательский интерфейс |
| ViewModels | 3 | MVVM логика |
| Services | 4 | Бизнес-логика и работа с данными |
| Models | 2 | Сущности данных |
| Data | 1 | Entity Framework DbContext |
| Converters | 1 | Конвертеры для XAML binding |
| Конфигурация | 6 | Конфиг проекта, программы и приложения |
| Документация | 4 | Руководства и описания |
| **ИТОГО** | **27** | **Основные файлы проекта** |

---

## 🔗 Зависимости между файлами

### Views → ViewModels → Services → Data → Models

```
CitiesPage.xaml
    ↓ (BindingContext)
CitiesViewModel.cs
    ↓ (использует)
ICityService
    ↓ (реализует)
CityService.cs
    ↓ (использует)
TourGuideDbContext.cs
    ↓ (работает с)
City.cs (Model)
```

### Детальный поток:
```
CityDetailPage.xaml (XAML UI)
    ↓ BindingContext
CityDetailViewModel.cs (MVVM)
    ↓ Dependency Injection
├── ICityService → CityService
│   └── TourGuideDbContext.cs
│       ├── Cities (DbSet)
│       └── City.cs (Model)
└── IAttractionService → AttractionService
    └── TourGuideDbContext.cs
        ├── Attractions (DbSet)
        └── Attraction.cs (Model)
```

---

## 📝 Основные классы и интерфейсы

### Models
- `City` - Представляет город (Id, Name, Region, Population, History, ImageUrl, Attractions)
- `Attraction` - Представляет достопримечательность (Id, Name, History, ImageUrl, WorkingHours, TicketPrice, CityId)

### Services & Interfaces
- `ICityService` - Интерфейс для работы с городами
  - `GetAllCitiesAsync()` - Получить все города
  - `GetCityByIdAsync(id)` - Получить город по ID
  - `SearchCitiesAsync(searchTerm)` - Поиск городов
- `IAttractionService` - Интерфейс для работы с достопримечательностями
  - `GetAttractionsByCityAsync(cityId)` - Получить достопримечательности города
  - `GetAttractionByIdAsync(id)` - Получить достопримечательность по ID

### ViewModels (MVVM Communities Toolkit)
- `CitiesViewModel` - Управление списком городов, поиск
  - `LoadCitiesCommand` - Загрузка городов
  - `SearchCommand` - Поиск городов
  - `SelectCityCommand` - Выбор города
- `CityDetailViewModel` - Управление деталями города и список достопримечательностей
  - `SelectAttractionCommand` - Выбор достопримечательности
- `AttractionDetailViewModel` - Отображение деталей достопримечательности

### Views (XAML Pages)
- `CitiesPage` - Главная страница со списком городов и поиском
- `CityDetailPage` - Страница с информацией о городе и его достопримечательностями
- `AttractionDetailPage` - Страница с полной информацией о достопримечательности

### Data Access
- `TourGuideDbContext` - Entity Framework DbContext для PostgreSQL
  - Конфигурация Npgsql
  - Entity configurations
  - Seed data initialization

### Converters
- `NotNullOrEmptyConverter` - Конвертер для проверки пустых значений (для видимости элементов)
- `InverseBoolConverter` - Инверсия булевых значений

---

## 🚀 Точки входа приложения

1. **Program.cs** - Точка входа приложения, инициализирует MauiApp
2. **MauiProgram.cs** - Конфигурация MAUI, регистрация сервисов в DI контейнере
3. **App.xaml.cs** - Инициализация главной оболочки (AppShell)
4. **AppShell.xaml** - Определение навигации и маршрутов приложения

---

## 📡 Подключение БД

**Строка подключения** (в `TourGuideDbContext.cs`):
```
Host=localhost;Port=5432;Database=tour_guide;Username=postgres;Password=postgres
```

**Провайдер**: Npgsql.EntityFrameworkCore.PostgreSQL v8.0.0

**Таблицы**:
- `Cities` - Хранит информацию о городах
- `Attractions` - Хранит информацию о достопримечательностях

---

## 🔄 NuGet пакеты

```xml
<PackageReference Include="Microsoft.Maui.Controls" Version="8.0.92" />
<PackageReference Include="Microsoft.EntityFrameworkCore" Version="8.0.0" />
<PackageReference Include="Npgsql.EntityFrameworkCore.PostgreSQL" Version="8.0.0" />
<PackageReference Include="CommunityToolkit.Mvvm" Version="8.2.2" />
```

---

## 🎯 Мета-информация проекта

- **Название**: TourGuide
- **Версия**: 1.0.0
- **Целевая платформа**: .NET 8.0
- **Язык**: C# 12.0
- **Архитектура**: MVVM + Service Layer + Repository pattern
- **БД**: PostgreSQL 12+
- **Поддерживаемые платформы**: iOS, Android, macOS, Windows

---

Последнее обновление: 2024-05-18
