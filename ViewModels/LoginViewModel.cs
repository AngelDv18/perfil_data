using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using Microsoft.Maui.Controls;
using System.IO;
using Microsoft.Maui.Storage;
using projectfinal.Models;
using projectfinal.Services;
using System.Text.RegularExpressions;
using projectfinal.Views;
using projectfinal.ViewModels;


using projectfinal.Models.projectfinal.Models;




namespace projectfinal.ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        private readonly DatabaseService _dbService;

        public LoginViewModel(DatabaseService dbService)
        {
            _dbService = dbService;
            LoginCommand = new Command(OnLogin);
            ClearCommand = new Command(OnClear);
            RegisterCommand = new Command(OnRegister);
        }

        private string _username = "";
        public string Username
        {
            get => _username;
            set { _username = value; OnPropertyChanged(); }
        }

        private string _password = "";
        public string Password
        {
            get => _password;
            set { _password = value; OnPropertyChanged(); }
        }

        public ICommand LoginCommand { get; }
        public ICommand ClearCommand { get; }
        public ICommand RegisterCommand { get; }

        private async void OnLogin()
        {
            if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
            {
                await Application.Current.MainPage.DisplayAlert("Error", "Usuario y contraseña son obligatorios", "Ok");
                return;
            }
            if (Username.Length < 3 || Password.Length < 4)
            {
                await Application.Current.MainPage.DisplayAlert("Error", "El usuario debe tener al menos 3 caracteres y la contraseña 4.", "Ok");
                return;
            }
            if (!Regex.IsMatch(Username, @"^[a-zA-Z0-9]+$"))
            {
                await Application.Current.MainPage.DisplayAlert("Error", "El usuario solo debe contener caracteres alfanuméricos", "Ok");
                return;
            }

            var user = _dbService.GetUserByUsername(Username);
            if (user == null)
            {
                await Application.Current.MainPage.DisplayAlert("Registro", "El usuario no existe. Por favor, regístrese.", "Ok");
                return;
            }
            else
            {
                if (user.Password != Password)
                {
                    await Application.Current.MainPage.DisplayAlert("Error", "Contraseña incorrecta", "Ok");
                    return;
                }
                // Guarda el usuario en Preferences para la sesión
                Preferences.Default.Set("Username", Username);

                // Si es admin, se dirige a la vista de usuarios; caso contrario, a la vista de perfil
                if (Username.ToLower() == "admin" )
                {
                    await Shell.Current.GoToAsync("userlist");
                }
                else
                {
                    await Shell.Current.GoToAsync("profile");
                }
            }
        }

        private void OnClear()
        {
            Username = "";
            Password = "";
        }

        private async void OnRegister()
        {
            await Shell.Current.GoToAsync("registration");
        }
    }
}
