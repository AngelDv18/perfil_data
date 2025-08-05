using Microsoft.Maui.Controls;
using projectfinal.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace projectfinal.Views;

public partial class RegistrationPage : ContentPage
{
    public RegistrationPage(RegistrationViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    public RegistrationPage() : this(App.Services.GetService<RegistrationViewModel>())
    {
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await RegistrationContainer.FadeTo(1, 800);
    }
}