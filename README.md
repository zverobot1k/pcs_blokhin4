# Туристический Путеводитель - TourGuide

Интерактивное мобильное приложение для просмотра информации о городах России и их достопримечательностях.

## 📋 Функциональность

### Основные возможности:
- **Список городов**: Просмотр доступных городов с кратким описанием, регионом, населением и фотографией
- **Поиск городов**: Поиск по названию города и региону
- **Детальная информация о городе**: Название, регион, население, история, герб и фото
- **Список достопримечательностей**: Просмотр всех достопримечательностей города
- **Информация о достопримечательности**: Название, история, фото, часы работы, стоимость входа

## 🛠️ Технологический Стек

- **Фреймворк**: .NET MAUI 8.0 (кроссплатформенное мобильное приложение)
- **Язык**: C# 12
- **БД**: PostgreSQL
- **ORM**: Entity Framework Core 8.0
- **Архитектура**: MVVM (Model-View-ViewModel)
- **Архитектура паттерна**: Repository + Service Layer

### Поддерживаемые платформы:
- iOS
- Android
- macOS (Mac Catalyst)
- Windows

## 📁 Структура Проекта

```
TourGuide/
├── Models/                      # Модели данных
│   ├── City.cs                 # Модель города
│   └── Attraction.cs           # Модель достопримечательности
├── Data/                        # Слой доступа к данным
│   └── TourGuideDbContext.cs   # Entity Framework DbContext
├── Services/                    # Бизнес-логика
│   ├── ICityService.cs         # Интерфейс сервиса городов
│   ├── CityService.cs          # Сервис городов
│   ├── IAttractionService.cs   # Интерфейс сервиса достопримечательностей
│   └── AttractionService.cs    # Сервис достопримечательностей
├── ViewModels/                  # MVVM ViewModels
│   ├── CitiesViewModel.cs      # ViewModel списка городов
│   ├── CityDetailViewModel.cs  # ViewModel деталей города
│   └── AttractionDetailViewModel.cs # ViewModel деталей достопримечательности
├── Views/                       # XAML страницы UI
│   ├── CitiesPage.xaml         # Страница списка городов
│   ├── CitiesPage.xaml.cs      # Code-behind для CitiesPage
│   ├── CityDetailPage.xaml     # Страница деталей города
│   ├── CityDetailPage.xaml.cs  # Code-behind для CityDetailPage
│   ├── AttractionDetailPage.xaml # Страница деталей достопримечательности
│   └── AttractionDetailPage.xaml.cs # Code-behind для AttractionDetailPage
├── Converters/                  # Конвертеры для XAML binding
│   └── ValueConverters.cs       # Кастомные конвертеры значений
├── Resources/                   # Ресурсы приложения
│   └── Images/                  # Папка для изображений
├── App.xaml                     # Главное приложение XAML
├── App.xaml.cs                  # Code-behind для App
├── AppShell.xaml               # Навигация приложения
├── AppShell.xaml.cs            # Code-behind для AppShell
├── MauiProgram.cs              # Конфигурация MAUI приложения
├── Program.cs                  # Точка входа приложения
└── TourGuide.csproj            # Файл проекта
```

## 🗄️ Модели Данных

### City (Город)
```csharp
public class City
{
    public int Id { get; set; }
    public string Name { get; set; }           // Название города
    public string Region { get; set; }         // Регион
    public int Population { get; set; }        // Население
    public string ShortDescription { get; set; } // Краткое описание
    public string FullDescription { get; set; }  // Полное описание
    public string History { get; set; }        // История
    public string ImageUrl { get; set; }       // URL изображения
    public string CoatOfArmsUrl { get; set; }  // URL герба
    public ICollection<Attraction> Attractions { get; set; } // Связанные достопримечательности
}
```

### Attraction (Достопримечательность)
```csharp
public class Attraction
{
    public int Id { get; set; }
    public string Name { get; set; }           // Название
    public string History { get; set; }        // История
    public string ShortDescription { get; set; } // Краткое описание
    public string ImageUrl { get; set; }       // URL изображения
    public string WorkingHours { get; set; }   // Часы работы
    public decimal? TicketPrice { get; set; }  // Цена билета
    public string Currency { get; set; }       // Валюта (RUB по умолчанию)
    public int CityId { get; set; }            // ID города
    public City? City { get; set; }            // Связанный город
}
```

## 🔧 Установка и Конфигурация

### Требования:
- .NET 8.0 SDK или выше
- PostgreSQL 12+
- Visual Studio 2022 или Visual Studio Code

### Шаги установки:

#### 1. Клонирование проекта
```bash
git clone <repository-url>
cd TourGuide
```

#### 2. Установка PostgreSQL
```bash
# macOS (используя Homebrew)
brew install postgresql
brew services start postgresql

# Создание БД
createdb tour_guide

# Вход в psql
psql tour_guide
```

#### 3. Создание пользователя PostgreSQL (если нужно)
```sql
CREATE USER postgres WITH PASSWORD 'postgres';
ALTER ROLE postgres SUPERUSER CREATEDB;
```

#### 4. Восстановление/Создание БД
```bash
# Применение миграций (если используются)
dotnet ef database update

# Или просто запуск приложения (БД создастся автоматически)
```

#### 5. Конфигурация строки подключения
Отредактируйте `Data/TourGuideDbContext.cs`:
```csharp
protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
{
    var connectionString = "Host=localhost;Port=5432;Database=tour_guide;Username=postgres;Password=postgres";
    optionsBuilder.UseNpgsql(connectionString);
}
```

### Восстановление зависимостей:
```bash
dotnet restore
```

## ▶️ Запуск Приложения

### Запуск на локальной машине:
```bash
# Как WinUI (Windows)
dotnet build -f net8.0-windows10.0.19041.0

# Как Cocoa (macOS)
dotnet build -f net8.0-maccatalyst

# Как iOS (Simulator)
dotnet build -f net8.0-ios -c Debug

# Как Android (Emulator)
dotnet build -f net8.0-android -c Debug
```

### Или используя Visual Studio:
1. Откройте `TourGuide.csproj` в Visual Studio
2. Выберите целевую платформу в выпадающем меню (iOS, Android, Windows, macOS)
3. Нажмите `Run` (F5)

## 🗄️ Инициализация БД

Приложение автоматически создает БД и заполняет ее test-данными при первом запуске:

**Города (3 шт):**
- Москва (столица России)
- Санкт-Петербург (северная столица)
- Казань (столица Татарстана)

**Достопримечательности (7 шт):**
- Красная площадь
- Московский Кремль
- Собор Василия Блаженного
- Зимний дворец
- Государственный Эрмитаж
- Казанский Кремль
- Мечеть Кул-Шариф

## 🎨 UI/UX Особенности

- **Responsive Design**: Адаптивный интерфейс под разные размеры экранов
- **RefreshView**: Возможность обновления списка городов свайпом вниз
- **CollectionView**: Эффективный рендеринг больших списков
- **Material Design**: Современный дизайн с использованием Material Color Palette
- **Поиск в реальном времени**: Моментальный поиск при вводе

## 🔐 Особенности Безопасности

- Использование Entity Framework Core для защиты от SQL-инъекций
- Валидация данных на уровне моделей
- Обработка ошибок при работе с БД

## 📊 Архитектура

### MVVM Паттерн:
- **Model**: `City`, `Attraction` (в папке Models/)
- **View**: XAML страницы (в папке Views/)
- **ViewModel**: Логика представления (в папке ViewModels/)

### Слои:
1. **Presentation Layer** (Views/ViewModels) - UI логика
2. **Business Layer** (Services) - Бизнес-логика
3. **Data Access Layer** (Data/DbContext) - Работа с БД
4. **Models** - Сущности данных

## 🧪 Тестирование

Services имеют fallback механизм - если БД недоступна, приложение использует локальные тестовые данные.

## 📝 Лицензия

MIT License

## 👨‍💻 Автор

TourGuide Application v1.0

## 🤝 Вклад

Для добавления нового функционала:
1. Создайте новую ветку
2. Внесите изменения
3. Создайте Pull Request

## 📞 Поддержка

Если у вас есть вопросы или проблемы, пожалуйста, откройте Issue в репозитории.

---

**Примечание**: Приложение использует PostgreSQL по умолчанию. Все URL изображений могут быть заменены на локальные пути или другие источники.
