namespace TourGuide;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            })
            .ConfigureServices();

        return builder.Build();
    }

    private static MauiAppBuilder ConfigureServices(this MauiAppBuilder builder)
    {
        builder
            .Services
            .AddSingleton<App>()
            .AddSingleton<AppShell>()
            .AddScoped<TourGuide.Views.CitiesPage>()
            .AddScoped<TourGuide.ViewModels.CitiesViewModel>()
            .AddScoped<TourGuide.Views.CityDetailPage>()
            .AddScoped<TourGuide.ViewModels.CityDetailViewModel>()
            .AddScoped<TourGuide.Views.AttractionDetailPage>()
            .AddScoped<TourGuide.ViewModels.AttractionDetailViewModel>()
            .AddSingleton<TourGuide.Data.TourGuideDbContext>()
            .AddScoped<TourGuide.Services.ICityService, TourGuide.Services.CityService>()
            .AddScoped<TourGuide.Services.IAttractionService, TourGuide.Services.AttractionService>();

        return builder;
    }
}
