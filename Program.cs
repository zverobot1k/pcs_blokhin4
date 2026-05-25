using TourGuide;

#if !MACCATALYST
namespace TourGuide;

public static class Program
{
    public static void Main()
    {
        #if WINDOWS
            WindowsRuntime.Init();
        #endif

        MauiApp app = MauiProgram.CreateMauiApp();
        app.Run();
    }
}
#endif
