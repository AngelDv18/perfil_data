using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using Microsoft.Maui.Controls;

namespace projectfinal.ViewModels
{
    public class IntroViewModel : BaseViewModel
    {
        public ICommand ContinueCommand { get; }

        public IntroViewModel()
        {
            ContinueCommand = new Command(async () =>
            {
                // Navega a la página de inicio de sesión.
                await Shell.Current.GoToAsync("login");
            });
        }
    }
}
