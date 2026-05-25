using TourGuide.Data;
using TourGuide.Models;

namespace TourGuide.Services;

public interface IAttractionService
{
    Task<IEnumerable<Attraction>> GetAttractionsByCityAsync(int cityId);
    Task<Attraction?> GetAttractionByIdAsync(int id);
}

public class AttractionService : IAttractionService
{
    private readonly TourGuideDbContext _context;

    public AttractionService(TourGuideDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Attraction>> GetAttractionsByCityAsync(int cityId)
    {
        return await Task.Run(() =>
        {
            try
            {
                return _context.Attractions
                    .Where(a => a.CityId == cityId)
                    .OrderBy(a => a.Name)
                    .ToList();
            }
            catch
            {
                return GetDefaultAttractions().Where(a => a.CityId == cityId);
            }
        });
    }

    public async Task<Attraction?> GetAttractionByIdAsync(int id)
    {
        return await Task.Run(() =>
        {
            try
            {
                return _context.Attractions.FirstOrDefault(a => a.Id == id);
            }
            catch
            {
                return GetDefaultAttractions().FirstOrDefault(a => a.Id == id);
            }
        });
    }

    private IEnumerable<Attraction> GetDefaultAttractions()
    {
        return new List<Attraction>
        {
            // Москва
            new() 
            { 
                Id = 1, 
                CityId = 1, 
                Name = "Красная площадь", 
                ShortDescription = "Главная площадь России",
                ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/b/b4/Red_Square_in_Moscow.jpg/1280px-Red_Square_in_Moscow.jpg",
                WorkingHours = "24/7",
                TicketPrice = 0
            },
            new() 
            { 
                Id = 2, 
                CityId = 1, 
                Name = "Собор Василия Блаженного", 
                ShortDescription = "Один из самых узнаваемых храмов мира",
                ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/4/4e/Saint_Basil%27s_Cathedral.jpg/1280px-Saint_Basil%27s_Cathedral.jpg",
                WorkingHours = "10:00-18:00",
                TicketPrice = 400
            },
            // Санкт-Петербург
            new() 
            { 
                Id = 3, 
                CityId = 2, 
                Name = "Зимний дворец", 
                ShortDescription = "Главный дворец царей России",
                ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/8/8f/Zimny_dvorets.jpg/1280px-Zimny_dvorets.jpg",
                WorkingHours = "10:30-18:00",
                TicketPrice = 700
            },
            new() 
            { 
                Id = 4, 
                CityId = 2, 
                Name = "Петропавловский собор", 
                ShortDescription = "Главный храм Петропавловской крепости",
                ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/8/8f/Peter_and_Paul_Cathedral.jpg/1280px-Peter_and_Paul_Cathedral.jpg",
                WorkingHours = "10:00-18:00",
                TicketPrice = 500
            }
        };
    }
}
