using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using Microsoft.Maui.Controls;
using projectfinal.Models;
using projectfinal.Services;
using Microsoft.Maui.Storage;
using projectfinal.Models.projectfinal.Models;



namespace projectfinal.ViewModels
{
    public class RegistrationViewModel : BaseViewModel
    {
        private readonly DatabaseService _dbService;

        public RegistrationViewModel(DatabaseService dbService)
        {
            _dbService = dbService;
            RegisterCommand = new Command(OnRegister);
            PickImageCommand = new Command(async () => await PickImageAsync());
            GoBackCommand = new Command(async () => await Shell.Current.GoToAsync("login"));
            // Valor inicial para el nombre del archivo
            SelectedImageFileName = "Ninguna imagen seleccionada";
        }

        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
        public string FullName { get; set; } = "";
        public int YearOfBirth { get; set; }
        public string Email { get; set; } = "";
        // Se asigna una imagen por defecto (solo el nombre del archivo, ubicado en Resources/Images)
        public string ProfileImage { get; set; } = "profile.png";

        // Nueva propiedad para mostrar el nombre del archivo seleccionado.
        private string _selectedImageFileName;
        public string SelectedImageFileName
        {
            get => _selectedImageFileName;
            set { _selectedImageFileName = value; OnPropertyChanged(); }
        }

        public ICommand RegisterCommand { get; }
        public ICommand PickImageCommand { get; }
        public ICommand GoBackCommand { get; }

        private async void OnRegister()
        {
            if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
            {
                await Application.Current.MainPage.DisplayAlert("Error", "Usuario y contraseña son obligatorios", "Ok");
                return;
            }

            var existingUser = _dbService.GetUserByUsername(Username);
            if (existingUser != null)
            {
                await Application.Current.MainPage.DisplayAlert("Error", "El usuario ya existe. Por favor, inicie sesión.", "Ok");
                return;
            }

            var newUser = new User
            {
                Username = Username,
                Password = Password,
                FullName = FullName,
                YearOfBirth = YearOfBirth,
                Email = Email,
                ProfileImage = ProfileImage // Se asigna la imagen seleccionada, o la imagen por defecto.
            };

            try
            {
                _dbService.AddUser(newUser);
                await Application.Current.MainPage.DisplayAlert("Registro", "Registro exitoso. Vuelva a iniciar sesión.", "Ok");
                // Al terminar el registro se navega automáticamente al login
                await Shell.Current.GoToAsync("login");
            }
            catch (System.Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Error", $"No se pudo registrar: {ex.Message}", "Ok");
            }
        }

        private async Task PickImageAsync()
        {
            try
            {
                var options = new PickOptions
                {
                    PickerTitle = "Selecciona una imagen de perfil",
                    FileTypes = FilePickerFileType.Images
                };

                var result = await FilePicker.PickAsync(options);
                if (result != null)
                {
                    // Se utiliza result.FullPath (o en producción se puede copiar al almacenamiento local).
                    ProfileImage = result.FullPath;
                    // Extrae solo el nombre del archivo
                    SelectedImageFileName = System.IO.Path.GetFileName(result.FullPath);
                    OnPropertyChanged(nameof(ProfileImage));
                    OnPropertyChanged(nameof(SelectedImageFileName));
                }
            }
            catch (System.Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Error", ex.Message, "Ok");
            }
        }
    }
}
