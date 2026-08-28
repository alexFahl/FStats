using FStats.Repository;
using Microsoft.Extensions.Logging;
using People;

namespace FStats
{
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
                    fonts.AddFont("Tomy_regular.ttf", "Tom_r");
                    fonts.AddFont("Tomy_medium.ttf", "Tom_m");
                    fonts.AddFont("Nexa-Heavy.ttf", "Nexa");
                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif
            string dbPath = FileAccessHelper.GetLocalFilePath("Match.fs_bd");
            builder.Services.AddSingleton<MatchRepository>(s => ActivatorUtilities.CreateInstance<MatchRepository>(s, dbPath));

            return builder.Build();
        }
    }
}
