using EretzIr.ViewModels;
using Microsoft.Maui.Controls;

namespace EretzIr.Views;

public partial class MainPage : ContentPage
{
    public MainPage(MainViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
