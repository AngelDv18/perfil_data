using projectfinal.ViewModels;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Compatibility;
using projectfinal.Services;
using Microsoft.Extensions.DependencyInjection;
using System.IO;
using Microsoft.Maui.Controls.Hosting;
using Microsoft.Maui;
using projectfinal.Views;
using Microsoft.Maui.Controls;
using Microsoft.Extensions.DependencyInjection;
using projectfinal.Helpers; // si se hace uso de controles personalizados



namespace projectfinal.Views;



public partial class LoginPage : ContentPage
{
    public LoginPage(LoginViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    public LoginPage() : this(App.Services.GetService<LoginViewModel>())
    {
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoginContainer.FadeTo(1, 800);
    }
}