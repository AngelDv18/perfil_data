using projectfinal.ViewModels;
using Microsoft.Maui.Controls;
using Microsoft.Extensions.DependencyInjection;
using System.IO;
using Microsoft.Maui.Controls.Hosting;
using Microsoft.Maui;
using projectfinal.Views;
using Microsoft.Maui.Controls.Xaml;




namespace projectfinal.Views;

public partial class UserListPage : ContentPage
{
    public UserListPage(UserListViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    public UserListPage() : this(App.Services.GetService<UserListViewModel>())
    {
    }

  
}