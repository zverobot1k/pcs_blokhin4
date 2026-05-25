#!/bin/zsh

# TourGuide - Быстрый запуск приложения

echo "🚀 TourGuide - Туристический путеводитель"
echo "=========================================="
echo ""

# Проверка .NET
echo "✅ Проверка .NET..."
DOTNET_VERSION=$(dotnet --version 2>/dev/null || echo "не установлен")
echo "   Версия .NET: $DOTNET_VERSION"

# Очистка предыдущих сборок
echo ""
echo "🧹 Очистка..."
rm -rf bin obj 2>/dev/null
echo "   Готово"

# Восстановление пакетов
echo ""
echo "📦 Восстановление пакетов..."
dotnet restore 2>&1 | grep -E "(succeeded|error)" || echo "Восстановление завершено"
echo "   Готово"

# Сборка проекта
echo ""
echo "🔨 Сборка проекта..."
BUILD_OUTPUT=$(dotnet build -f net9.0-maccatalyst -c Debug 2>&1)
if echo "$BUILD_OUTPUT" | grep -q "Build succeeded"; then
    echo "   ✅ Сборка успешна"
else
    echo "   ❌ Ошибка при сборке"
    echo "$BUILD_OUTPUT"
    exit 1
fi

# Информация о запуске
echo ""
echo "✅ Приложение готово к запуску!"
echo ""
echo "📌 Для запуска выполните:"
echo "   dotnet run -f net9.0-maccatalyst -c Debug --no-build"
echo ""
echo "OR"
echo ""
echo "   dotnet publish -f net9.0-maccatalyst -c Release"
echo ""
echo "=========================================="
echo ""
echo "📊 Информация о проекте:"
echo "   • Название: TourGuide"
echo "   • Версия: 1.0.0"
echo "   • Платформа: macOS (Mac Catalyst)"
echo "   • Данные:"
echo "     - Москва (2 достопримечательности)"
echo "     - Санкт-Петербург (2 достопримечательности)"
echo ""
