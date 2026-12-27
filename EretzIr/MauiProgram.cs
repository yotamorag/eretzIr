using EretzIr.Interfaces;
using EretzIr.Services;
using EretzIr.ViewModels;
using EretzIr.Views;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Maui.Hosting;

namespace EretzIr;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder.UseMauiApp<App>();

        // Register the service, ViewModel, and page for dependency injection.
        builder.Services.AddSingleton<IPlayerService, PlayerService>();
        builder.Services.AddTransient<MainViewModel>();
        builder.Services.AddTransient<MainPage>();

        return builder.Build();
    }
}
