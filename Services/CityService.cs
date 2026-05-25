using TourGuide.Data;
using TourGuide.Models;

namespace TourGuide.Services;

public interface ICityService
{
    Task<IEnumerable<City>> GetAllCitiesAsync();
    Task<City?> GetCityByIdAsync(int id);
    Task<IEnumerable<City>> SearchCitiesAsync(string searchTerm);
}

public class CityService : ICityService
{
    private readonly TourGuideDbContext _context;

    public CityService(TourGuideDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<City>> GetAllCitiesAsync()
    {
        return await Task.Run(() =>
        {
            try
            {
                return _context.Cities.ToList().AsEnumerable();
            }
            catch
            {
                // Return seed data if DB not available
                return GetDefaultCities();
            }
        });
    }

    public async Task<City?> GetCityByIdAsync(int id)
    {
        return await Task.Run(() =>
        {
            try
            {
                return _context.Cities.FirstOrDefault(c => c.Id == id);
            }
            catch
            {
                return GetDefaultCities().FirstOrDefault(c => c.Id == id);
            }
        });
    }

    public async Task<IEnumerable<City>> SearchCitiesAsync(string searchTerm)
    {
        return await Task.Run(() =>
        {
            try
            {
                return _context.Cities
                    .Where(c => c.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                               c.Region.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }
            catch
            {
                return GetDefaultCities()
                    .Where(c => c.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                               c.Region.Contains(searchTerm, StringComparison.OrdinalIgnoreCase));
            }
        });
    }

    private IEnumerable<City> GetDefaultCities()
    {
        return new List<City>
        {
            new City
            {
                Id = 1,
                Name = "Москва",
                Region = "Московская область",
                Population = 12678079,
                ShortDescription = "Столица России, политический и культурный центр",
                ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/a/a1/Moscow_06-2015_img4_Kremlin.jpg/1280px-Moscow_06-2015_img4_Kremlin.jpg",
                History = "Основана в 1147 году",
                Attractions = new List<Attraction>
                {
                    new() { Id = 1, Name = "Красная площадь", ShortDescription = "Главная площадь России" },
                    new() { Id = 2, Name = "Собор Василия Блаженного", ShortDescription = "Узнаваемый храм" }
                }
            },
            new City
            {
                Id = 2,
                Name = "Санкт-Петербург",
                Region = "Ленинградская область",
                Population = 5398064,
                ShortDescription = "Северная столица, город музеев и дворцов",
                ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/c/c5/Hermitage_in_Saint_Petersburg.jpg/1280px-Hermitage_in_Saint_Petersburg.jpg",
                History = "Основан в 1703 году Петром I",
                Attractions = new List<Attraction>
                {
                    new() { Id = 3, Name = "Зимний дворец", ShortDescription = "Главный дворец царей" },
                    new() { Id = 4, Name = "Петропавловский собор", ShortDescription = "Храм крепости" }
                }
            }
        };
    }
}
