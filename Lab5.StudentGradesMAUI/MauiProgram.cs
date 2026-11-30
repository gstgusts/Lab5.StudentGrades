using Lab5.StudentGradesData.Interfaces;
using Lab5.StudentGradesData.Services;
using Lab5.StudentGradesMAUI.ViewModels;
using Microsoft.Extensions.Logging;

namespace Lab5.StudentGradesMAUI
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
                });

            builder.Services.AddScoped<IStudentApiClient, StudentApiClient>();
            builder.Services.AddScoped<IStudentDataRepository, StudentDataRepository>();

            builder.Services.AddSingleton<MainPageViewModel>();
            builder.Services.AddSingleton<MainPage>();
            builder.Services.AddSingleton<GradesPageViewModel>();
            builder.Services.AddSingleton<GradesPage>();


#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
