using Microsoft.Maui;
using Microsoft.Maui.Hosting;

namespace TourGuide;

public static class MauiAppBuilderExtensions
{
    public static MauiAppBuilder ConfigureFonts(this MauiAppBuilder builder)
    {
        return builder.ConfigureFonts(fonts =>
        {
            fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
            fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
        });
    }
}
