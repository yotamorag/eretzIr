using EretzIr.Views;
using Microsoft.Maui.Controls;

namespace EretzIr;

public partial class App : Application
{
    public App(MainPage mainPage)
    {
        InitializeComponent();
        MainPage = mainPage;
    }
}
