using EretzIr.Interfaces;
using EretzIr.Services;
using EretzIr.ViewModels;
using EretzIr.Views;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Maui.Hosting;

namespace EretzIr;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder.UseMauiApp<App>();

        // Register dependencies so MAUI can construct pages and ViewModels.
        builder.Services.AddSingleton<IPlayerService, PlayerService>();
        builder.Services.AddTransient<MainViewModel>();
        builder.Services.AddTransient<MainPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
