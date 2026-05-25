# 🚀 Быстрый старт TourGuide

Это руководство поможет вам быстро запустить приложение TourGuide.

## ⚡ За 5 минут до запуска

### Шаг 1: Установка зависимостей
```bash
# Убедитесь, что у вас установлены:
# - .NET 8.0 SDK
# - PostgreSQL

dotnet --version  # должно быть 8.0 или выше
psql --version    # должно быть 12 или выше
```

### Шаг 2: Инициализация БД

#### macOS / Linux:
```bash
# Дать разрешение на выполнение скрипта
chmod +x setup-postgres.sh

# Запустить скрипт
./setup-postgres.sh
```

#### Windows (PowerShell):
```powershell
# Создать БД вручную
psql -U postgres -c "CREATE DATABASE tour_guide;"
```

### Шаг 3: Восстановление зависимостей
```bash
dotnet restore
```

### Шаг 4: Запуск приложения

#### macOS:
```bash
dotnet build -f net8.0-maccatalyst
dotnet run -f net8.0-maccatalyst
```

#### Windows:
```bash
dotnet build -f net8.0-windows10.0.19041.0
dotnet run -f net8.0-windows10.0.19041.0
```

#### iOS (на компьютере с macOS):
```bash
dotnet build -f net8.0-ios -c Debug
```

#### Android:
```bash
dotnet build -f net8.0-android -c Debug
```

### Шаг 5: Использование приложения

1. **Просмотр городов**: Откроется список с 3 тестовыми городами
2. **Поиск**: Используйте поле поиска для фильтрации городов
3. **Выбор города**: Нажмите на город для просмотра деталей
4. **Просмотр достопримечательностей**: На странице города видны все достопримечательности
5. **Выбор достопримечательности**: Нажмите для просмотра полной информации

---

## 🐛 Решение проблем

### Ошибка: "Could not connect to PostgreSQL"
```
Решение:
1. Убедитесь, что PostgreSQL запущен
   macOS: brew services start postgresql
   Linux: sudo systemctl start postgresql

2. Проверьте строку подключения в Data/TourGuideDbContext.cs
   По умолчанию: Host=localhost;Port=5432;Database=tour_guide;Username=postgres;Password=postgres
```

### Ошибка: "NuGet packages not found"
```
Решение:
dotnet restore
dotnet nuget locals all --clear
dotnet restore
```

### На macOS MAUI не запускается
```
Решение:
1. Убедитесь что установлен Xcode Command Line Tools:
   xcode-select --install

2. Полная переустановка MAUI:
   dotnet workload restore

3. Переустановка пакетов:
   rm -rf bin obj
   dotnet restore
```

---

## 📱 Версия приложения с вспомогательными данными

При первом запуске приложение автоматически:
1. ✅ Создает БД PostgreSQL
2. ✅ Создает таблицы Cities и Attractions
3. ✅ Заполняет 3 города (Москва, СПб, Казань)
4. ✅ Заполняет 7 достопримечательностей

---

## 🔗 Важные файлы

- **README.md** - Полная документация проекта
- **IMPLEMENTATION_GUIDE.md** - Описание реализации каждого требования
- **TourGuide.csproj** - Конфигурация проекта
- **appsettings.json** - Параметры подключения БД

---

## 💡 Полезные команды

```bash
# Просмотр версии .NET
dotnet --version

# Проверка установленных workload-ов MAUI
dotnet workload list

# Установка MAUI workload
dotnet workload install maui

# Очистка проекта
dotnet clean

# Полная пересборка
dotnet clean && dotnet build

# Запуск тестов (если есть)
dotnet test

# Публикация (в зависимости от платформы)
dotnet publish -f net8.0-windows10.0.19041.0
```

---

## 📚 Дополнительно

- [Документация .NET MAUI](https://learn.microsoft.com/en-us/dotnet/maui/)
- [Документация Entity Framework Core](https://learn.microsoft.com/en-us/ef/core/)
- [PostgreSQL документация](https://www.postgresql.org/docs/)
- [Community Toolkit MVVM](https://learn.microsoft.com/en-us/dotnet/communitytoolkit/mvvm/)

---

## ✅ Чек-лист перед запуском

- [ ] .NET 8.0 SDK установлен
- [ ] PostgreSQL установлен и запущен
- [ ] БД `tour_guide` создана
- [ ] Зависимости восстановлены (`dotnet restore`)
- [ ] Проект собран успешно (`dotnet build`)
- [ ] Строка подключения к БД правильная

---

💻 **Готово к запуску!**

```bash
dotnet run
```

Для вопросов и проблем см. README.md или IMPLEMENTATION_GUIDE.md

---

**v1.0.0** - 2024
