# Eretz Ir — MVVM starter

A minimal .NET MAUI starter project for learning the MVVM architecture.

## Included structure

- **Models** — application data models.
- **Views** — XAML screens and their code-behind.
- **ViewModels** — presentation state, property notifications, and commands.
- **Interfaces** — contracts implemented by services.
- **Services** — reusable application logic.
- **MauiProgram.cs** — dependency-injection registrations.
- **App.xaml / App.xaml.cs** — application startup.

## Demo

The starter screen displays a player's name and score. The buttons add a point and reset the score. The View binds to the ViewModel; the ViewModel uses an interface to call the service.

## Open in Visual Studio

1. Clone or download this repository.
2. Open `EretzIr.sln` in Visual Studio with the **.NET Multi-platform App UI development** workload installed.
3. Restore NuGet packages.
4. Select an available target, such as Windows Machine or an Android emulator, and run.

### Target framework note

The project targets .NET MAUI 11. If the .NET 11 SDK/workload is not installed in your Visual Studio installation, change each `net11.0` target in `EretzIr.csproj` to the MAUI/.NET version installed on your machine (for example, `net10.0`).

This is only the MVVM foundation. It does not yet implement the Eretz Ir game, database, validation, or additional screens.
