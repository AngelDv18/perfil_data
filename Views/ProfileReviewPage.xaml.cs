using Microsoft.Maui.Controls;
using projectfinal.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace projectfinal.Views;

public partial class ProfileReviewPage : ContentPage
{
    public ProfileReviewPage(ProfileReviewViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    public ProfileReviewPage() : this(App.Services.GetService<ProfileReviewViewModel>())
    {
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await ProfileContainer.FadeTo(1, 800);
    }
}
