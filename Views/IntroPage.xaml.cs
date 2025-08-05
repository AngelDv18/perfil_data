using projectfinal.ViewModels;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Compatibility;
using projectfinal.Services;
using Microsoft.Extensions.DependencyInjection;
using projectfinal.Views;
using System.IO;
using Microsoft.Maui.Controls.Hosting;
using Microsoft.Maui;
using projectfinal.Helpers; // si se hace uso de controles personalizados
using Microsoft.Maui.Controls;
using System.Threading.Tasks;




namespace projectfinal.Views;

public partial class IntroPage : ContentPage
{

    // Bandera para evitar navegación duplicada
    private bool _navigated = false;

    public IntroPage(IntroViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    public IntroPage() : this(App.Services.GetService<IntroViewModel>())
    {
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        // Realiza la animación de fade-in en el mensaje
        await welcomeLabel.FadeTo(1, 8000);

        // Espera 5 segundos
        await Task.Delay(5000);

        // Si no se ha navegado aún, nava al LoginPage
        if (!_navigated)
        {
            _navigated = true;
            await Shell.Current.GoToAsync("login");
        }
        else
        {
            _navigated = false;
            await welcomeLabel.FadeTo(1, 3000);
        }

    }

}
