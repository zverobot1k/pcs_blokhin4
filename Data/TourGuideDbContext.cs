using Microsoft.EntityFrameworkCore;
using TourGuide.Models;

namespace TourGuide.Data;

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
        base.OnModelCreating(modelBuilder);

        // City configuration
        modelBuilder.Entity<City>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Region).HasMaxLength(100);
            entity.Property(e => e.ShortDescription).HasMaxLength(500);
            entity.Property(e => e.ImageUrl).HasMaxLength(255);
            entity.Property(e => e.CoatOfArmsUrl).HasMaxLength(255);
            entity.HasMany(e => e.Attractions)
                .WithOne(a => a.City)
                .HasForeignKey(a => a.CityId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Attraction configuration
        modelBuilder.Entity<Attraction>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.ShortDescription).HasMaxLength(500);
            entity.Property(e => e.ImageUrl).HasMaxLength(255);
            entity.Property(e => e.WorkingHours).HasMaxLength(50);
            entity.Property(e => e.Currency).HasMaxLength(100).HasDefaultValue("RUB");
        });

        // Seed data
        SeedData(modelBuilder);
    }

    private void SeedData(ModelBuilder modelBuilder)
    {
        var cities = new List<City>
        {
            new City
            {
                Id = 1,
                Name = "Москва",
                Region = "Московская область",
                Population = 12678079,
                ShortDescription = "Столица России, политический и культурный центр",
                FullDescription = "Москва — столица Российской Федерации, крупнейший город России. Политический, экономический, культурный, научный и транспортный центр страны. Расположена на реке Москве в Центральной России.",
                History = "Москва основана в 1147 году князем Юрием Долгоруким. За восемь столетий она превратилась из небольшого укреплённого поселения в столицу и один из крупнейших городов мира.",
                ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/a/a1/Moscow_06-2015_img4_Kremlin.jpg/1280px-Moscow_06-2015_img4_Kremlin.jpg",
                CoatOfArmsUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/3/3e/Coat_of_Arms_of_Moscow.svg/320px-Coat_of_Arms_of_Moscow.svg.png"
            },
            new City
            {
                Id = 2,
                Name = "Санкт-Петербург",
                Region = "Ленинградская область",
                Population = 5398064,
                ShortDescription = "Северная столица, город музеев и дворцов",
                FullDescription = "Санкт-Петербург — второй по численности населения город России. Является важнейшим культурным центром и крупнейшим объектом культурного наследия России. Город расположен на берегах Невы и является одним из самых красивых городов мира.",
                History = "Санкт-Петербург основан в 1703 году Петром I как новая столица Российской империи. Город расположен на Неве и был центром русской культуры и политики на протяжении двух столетий.",
                ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/c/c5/Hermitage_in_Saint_Petersburg.jpg/1280px-Hermitage_in_Saint_Petersburg.jpg",
                CoatOfArmsUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/0/08/Coat_of_Arms_of_Saint_Petersburg.svg/320px-Coat_of_Arms_of_Saint_Petersburg.svg.png"
            }
        };

        var attractions = new List<Attraction>
        {
            // Москва attractions
            new Attraction
            {
                Id = 1,
                CityId = 1,
                Name = "Красная площадь",
                ShortDescription = "Главная площадь России, исторический центр Москвы",
                History = "Красная площадь — одна из самых известных площадей мира. На её территории расположены Московский Кремль, Собор Василия Блаженного и Мавзолей Ленина. Площадь получила своё нынешнее имя в 16 веке.",
                ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/b/b4/Red_Square_in_Moscow.jpg/1280px-Red_Square_in_Moscow.jpg",
                WorkingHours = "24/7",
                TicketPrice = 0,
                Currency = "RUB"
            },
            new Attraction
            {
                Id = 2,
                CityId = 1,
                Name = "Собор Василия Блаженного",
                ShortDescription = "Один из самых узнаваемых храмов мира",
                History = "Храм Василия Блаженного — православный храм на Красной площади в Москве. Построен в 1555—1561 годах по указу царя Ивана Грозного. Официальное название — Собор Покрова Пресвятой Богородицы, что на Рву.",
                ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/4/4e/Saint_Basil%27s_Cathedral.jpg/1280px-Saint_Basil%27s_Cathedral.jpg",
                WorkingHours = "10:00-18:00",
                TicketPrice = 400,
                Currency = "RUB"
            },

            // Санкт-Петербург attractions
            new Attraction
            {
                Id = 3,
                CityId = 2,
                Name = "Зимний дворец",
                ShortDescription = "Главный дворец царей России, ныне часть Эрмитажа",
                History = "Зимний дворец — бывшая официальная зимняя резиденция российских императоров. Построен в 1754—1762 годах архитектором Франческо Растрелли. В настоящее время входит в состав Государственного Эрмитажа.",
                ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/8/8f/Zimny_dvorets.jpg/1280px-Zimny_dvorets.jpg",
                WorkingHours = "10:30-18:00",
                TicketPrice = 700,
                Currency = "RUB"
            },
            new Attraction
            {
                Id = 4,
                CityId = 2,
                Name = "Петропавловский собор",
                ShortDescription = "Главный храм Петропавловской крепости",
                History = "Петропавловский собор — главный храм Петропавловской крепости в Санкт-Петербурге. Построен в 1712—1733 годах. В соборе похоронены российские императоры, начиная с Петра I.",
                ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/8/8f/Peter_and_Paul_Cathedral.jpg/1280px-Peter_and_Paul_Cathedral.jpg",
                WorkingHours = "10:00-18:00",
                TicketPrice = 500,
                Currency = "RUB"
            }
        };

        modelBuilder.Entity<City>().HasData(cities);
        modelBuilder.Entity<Attraction>().HasData(attractions);
    }
}
