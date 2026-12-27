# Eretz Ir — MVVM starter

A minimal .NET MAUI Android starter project for learning MVVM.

## Included structure

- **Models** — application data models.
- **Views** — XAML screens and their code-behind.
- **ViewModels** — presentation state, property notifications, and commands.
- **Interfaces** — contracts implemented by services.
- **Services** — reusable application logic.
- **Platforms/Android** — Android app entry point and manifest.
- **MauiProgram.cs** — dependency-injection registrations.
- **App.xaml / App.xaml.cs** — application startup.

## Demo

The starter screen displays a player's name and score. The buttons add a point and reset the score. The View binds to the ViewModel; the ViewModel uses an interface to call the service.

## Open in Visual Studio 2026

1. Install the **.NET Multi-platform App UI development** workload.
2. Open `EretzIr.sln`.
3. Restore NuGet packages.
4. Select an Android emulator or connected Android device and run.

This starter intentionally targets Android only to avoid unrelated Windows packaging configuration while learning the app. It targets .NET 11 and uses the MAUI version supplied by the installed .NET 11 MAUI workload.

This is the MVVM foundation only. It does not yet implement the Eretz Ir game or a database.
