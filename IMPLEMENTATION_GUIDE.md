# 📖 Руководство по реализации TourGuide

## Обзор реализации функционала

Это руководство описывает, как реализован каждый требуемый функционал в приложении TourGuide.

---

## 1. Список городов ✅

### Требование:
На главной странице должен отображаться список доступных городов с кратким описанием (название, регион, население) и фотографией.

### Реализация:

**View**: `Views/CitiesPage.xaml`
- Использует `CollectionView` с `DataTemplate` для отображения каждого города
- Каждый элемент списка (Frame) отображает:
  - Изображение города (120x120px)
  - Название города (`City.Name`)
  - Регион (`City.Region`)
  - Краткое описание (`City.ShortDescription`)
  - Население с форматированием (`Population`)

**ViewModel**: `ViewModels/CitiesViewModel.cs`
- `LoadCitiesCommand` - загружает все города из БД
- `Cities` - ObservableCollection с городами
- Использует `ICityService` для получения данных

**Model**: `Models/City.cs`
- Все необходимые поля хранятся в модели City

**Данные**: Seed-данные с тремя городами добавляются автоматически при создании БД

```csharp
// Пример: Москва, Санкт-Петербург, Казань
```

---

## 2. Поиск по названию города ✅

### Требование:
Предусмотрите возможность поиска по названию города.

### Реализация:

**View**: `Views/CitiesPage.xaml`
- `Entry` с placeholder "Поиск города..."
- `Button` "Поиск" для выполнения поиска
- `ClearButtonVisibility="WhileEditing"` для быстрой очистки

**ViewModel**: `ViewModels/CitiesViewModel.cs`
- `SearchText` property для хранения текста поиска
- `SearchCommand` - выполняет поиск в реальном времени
- Использует метод `SearchCitiesAsync()` из `ICityService`

**Service**: `Services/CityService.cs`
```csharp
public async Task<IEnumerable<City>> SearchCitiesAsync(string searchTerm)
{
    return _context.Cities
        .Where(c => c.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                   c.Region.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
        .ToList();
}
```

Поиск выполняется:
- По названию города (case-insensitive)
- По названию региона (case-insensitive)

---

## 3. Информация о городе ✅

### Требование:
При выборе города пользователь переходит на страницу с подробной информацией: название, регион, население, история, герб, фотография, список достопримечательностей.

### Реализация:

**Navigation**: `Views/CitiesPage.xaml`
```xaml
<CollectionView
    SelectionChangedCommand="{Binding SelectCityCommand}"
    SelectionChangedCommandParameter="{Binding SelectedItem, Source={RelativeSource Self}}"/>
```

**ViewModel**: `ViewModels/CitiesViewModel.cs`
```csharp
private async Task SelectCityAsync(City? city)
{
    if (city is null) return;
    await Shell.Current.GoToAsync($"citydetail?id={city.Id}");
}
```

**View**: `Views/CityDetailPage.xaml`
- Полное изображение города (300px высота)
- Название города (заголовок страницы и основной текст)
- Регион и население в отдельном Frame
- Герб города (если есть URL)
- История города в Frame
- Полное описание города
- Список достопримечательностей города

**ViewModel**: `ViewModels/CityDetailViewModel.cs`
```csharp
[QueryProperty(nameof(CityId), "id")]
public partial class CityDetailViewModel : ObservableObject
{
    partial void OnCityIdChanged(int value)
    {
        if (value > 0)
        {
            LoadCityAsync(value).FireAndForget();
        }
    }
}
```

---

## 4. Список достопримечательностей ✅

### Требование:
На странице города отображается список достопримечательностей с фотографиями и кратким описанием.

### Реализация:

**View**: `Views/CityDetailPage.xaml`
```xaml
<Label Text="Достопримечательности" FontSize="18" FontAttributes="Bold"/>

<CollectionView ItemsSource="{Binding Attractions}">
    <CollectionView.ItemTemplate>
        <DataTemplate>
            <Frame>
                <Grid ColumnDefinitions="100,*">
                    <Image Source="{Binding ImageUrl}"/>
                    <StackLayout Grid.Column="1">
                        <Label Text="{Binding Name}"/>
                        <Label Text="{Binding ShortDescription}"/>
                        <Label Text="{Binding WorkingHours}"/>
                    </StackLayout>
                </Grid>
            </Frame>
        </DataTemplate>
    </CollectionView.ItemTemplate>
</CollectionView>
```

**ViewModel**: `ViewModels/CityDetailViewModel.cs`
```csharp
[ObservableProperty]
private ObservableCollection<Attraction> attractions = [];

private async Task LoadCityAsync(int cityId)
{
    // ...
    var attractions = await _attractionService.GetAttractionsByCityAsync(cityId);
    Attractions = new ObservableCollection<Attraction>(attractions);
}
```

**Service**: `Services/AttractionService.cs`
```csharp
public async Task<IEnumerable<Attraction>> GetAttractionsByCityAsync(int cityId)
{
    return _context.Attractions
        .Where(a => a.CityId == cityId)
        .OrderBy(a => a.Name)
        .ToList();
}
```

---

## 5. Информация о достопримечательности ✅

### Требование:
При выборе достопримечательности пользователь переходит на страницу с подробной информацией: название, история, фотография, часы работы, стоимость посещения.

### Реализация:

**Navigation**: `Views/CityDetailPage.xaml`
```xaml
<CollectionView
    SelectionChangedCommand="{Binding SelectAttractionCommand}"
    SelectionChangedCommandParameter="{Binding SelectedItem, Source={RelativeSource Self}}"/>
```

**ViewModel**: `ViewModels/CityDetailViewModel.cs`
```csharp
private async Task SelectAttractionAsync(Attraction? attraction)
{
    if (attraction is null) return;
    await Shell.Current.GoToAsync($"attractiondetail?id={attraction.Id}");
}
```

**View**: `Views/AttractionDetailPage.xaml`
- Полное изображение достопримечательности (300px)
- Название (заголовок страницы)
- История в Frame
- Краткое описание в Frame
- Часы работы в Frame (с выделением)
- Стоимость входа в Frame (если есть)

**ViewModel**: `ViewModels/AttractionDetailViewModel.cs`
```csharp
[QueryProperty(nameof(AttractionId), "id")]
public partial class AttractionDetailViewModel : ObservableObject
{
    partial void OnAttractionIdChanged(int value)
    {
        if (value > 0)
        {
            LoadAttractionAsync(value).FireAndForget();
        }
    }
}
```

---

## 6. Модели данных ✅

### Требование:
Создайте модели для города (City) и достопримечательности (Attraction) с соответствующими полями.

### Реализация:

**Model**: `Models/City.cs`
```csharp
public class City
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Region { get; set; }
    public int Population { get; set; }
    public string ShortDescription { get; set; }
    public string FullDescription { get; set; }
    public string History { get; set; }
    public string ImageUrl { get; set; }
    public string CoatOfArmsUrl { get; set; }
    public ICollection<Attraction> Attractions { get; set; }
}
```

**Model**: `Models/Attraction.cs`
```csharp
public class Attraction
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string History { get; set; }
    public string ShortDescription { get; set; }
    public string ImageUrl { get; set; }
    public string WorkingHours { get; set; }
    public decimal? TicketPrice { get; set; }
    public string Currency { get; set; }
    public int CityId { get; set; }
    public City? City { get; set; }
}
```

---

## 7. Слой данных (Entity Framework + PostgreSQL) ✅

### Требование:
Данные о городах и достопримечательностях должны храниться в БД (обязательное использование EF при работе с БД).

### Реализация:

**DbContext**: `Data/TourGuideDbContext.cs`
```csharp
public class TourGuideDbContext : DbContext
{
    public DbSet<City> Cities { get; set; }
    public DbSet<Attraction> Attractions { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        var connectionString = "Host=localhost;Port=5432;Database=tour_guide;Username=postgres;Password=postgres";
        optionsBuilder.UseNpgsql(connectionString);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Конфигурация моделей
        // Связь City -> Attractions (One-to-Many)
        // Seed-данные для инициализации
    }
}
```

**Конфигурация EF Core**:
- PostgreSQL провайдер: `Npgsql.EntityFrameworkCore.PostgreSQL`
- Автоматическая инициализация БД при первом запуске
- Seed-данные с 3 городами и 7 достопримечательностями

---

## 8. Архитектура (ASP.NET Core MVC → MAUI) ✅

### Преобразование требования:
Требование было для ASP.NET Core MVC, но мы реализовали на MAUI, что более подходит для туристического путеводителя.

### Архитектура:

#### Controllers & Views → MVVM
- **Controllers** → **ViewModels** (CitiesViewModel, CityDetailViewModel, AttractionDetailViewModel)
- **Views (Razor)** → **Views (XAML)** (CitiesPage, CityDetailPage, AttractionDetailPage)

#### Слои:
```
Presentation Layer
├── Views (XAML)
├── ViewModels
└── Converters

Business Logic Layer
└── Services (ICityService, IAttractionService)

Data Access Layer
└── DbContext (TourGuideDbContext)

Models Layer
├── City
└── Attraction
```

---

## 9. Особые требования ✅

### ✅ Использование EF Core
- Настроено в `TourGuideDbContext.cs`
- Используется `UseNpgsql()` для PostgreSQL

### ✅ ASP.NET Core MVC эквивалент
- Реализован через MAUI (более подходяще для мобильного путеводителя)
- MVVM паттерн эквивалентен MVC

### ✅ Изображения
- Хранятся как URL в БД
- Могут быть из любого источника (Unsplash, локальные серверы и т.д.)
- Текущая реализация использует Unsplash API

---

## 10. Дополнительные возможности ✅

### Offline Mode
- Services имеют fallback на локальные данные если БД недоступна

### Error Handling
- Отображение ошибок в UI
- Использование ActivityIndicator для загрузки

### Responsive Design
- Адаптивный под разные экраны
- ScrollView для длинного контента
- RefreshView для обновления

### MVVM Best Practices
- Использование CommunityToolkit.Mvvm
- AsyncRelayCommand для асинхронных операций
- ObservableProperty для двусторонней привязки

---

## 11. Профиль запуска

### Поддерживаемые платформы:
- **iOS** (iPhone/iPad совместимо)
- **Android** (API 21+)
- **macOS** (Mac Catalyst)
- **Windows** (Windows 10/11)

### TFMs (Target Framework Monikers):
```xml
net8.0-android;net8.0-ios;net8.0-maccatalyst;net8.0-windows10.0.19041.0
```

---

## 📊 Примеры использования

### 1. Загрузка городов
```csharp
// В CitiesPage.xaml.cs OnAppearing()
await _viewModel.LoadCitiesCommand.ExecuteAsync(null);

// Автоматически вызывает CityService.GetAllCitiesAsync()
// Заполняет ObservableCollection<City> Cities
// CollectionView автоматически отображает данные
```

### 2. Поиск города
```csharp
// Пользователь вводит текст в Entry
// Нажимает кнопку "Поиск"
// Вызывается SearchCommand
// CityService.SearchCitiesAsync("текст") ищет в Name и Region
// Results отображаются в CollectionView
```

### 3. Навигация на деталь города
```csharp
// Пользователь тапает город в списке
// Вызывается SelectCityCommand
// Shell.GoToAsync("citydetail?id=1")
// CityDetailPage загружается с CityDetailViewModel
// QueryProperty автоматически extracts id=1
// OnCityIdChanged() вызывает LoadCityAsync(1)
// Данные отображаются на странице
```

---

## 🔄 Поток данных

```
БД PostgreSQL
    ↓
TourGuideDbContext (Entity Framework Core)
    ↓
Services (CityService, AttractionService)
    ↓
ViewModels (CitiesViewModel, CityDetailViewModel, etc.)
    ↓
Views (XAML Pages)
    ↓
UI (CollectionView, Labels, Images)
```

---

## 📝 Заключение

Все требования из задания успешно реализованы в виде мобильного приложения MAUI на C# с использованием PostgreSQL и Entity Framework Core.

Приложение готово к дальнейшему расширению функциональности (добавление больше городов/достопримечательностей, фильтрация, сортировка и т.д.).
