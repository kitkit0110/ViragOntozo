using Microsoft.Extensions.Logging;
using ViragOntozo.Services;
using ViragOntozo.ViewModels;
using ViragOntozo.Views;

namespace ViragOntozo;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        builder.Services.AddSingleton<PlantDatabase>();
        builder.Services.AddSingleton<PhotoService>();

        builder.Services.AddTransient<PlantListViewModel>();
        builder.Services.AddTransient<PlantDetailViewModel>();
        builder.Services.AddTransient<PlantEditViewModel>();

        builder.Services.AddTransient<PlantListPage>();
        builder.Services.AddTransient<PlantDetailPage>();
        builder.Services.AddTransient<PlantEditPage>();

        return builder.Build();
    }
}
