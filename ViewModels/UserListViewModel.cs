using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using projectfinal.Models;
using projectfinal.Services;
using Microsoft.Maui.Storage;
using System.Windows.Input;
using Microsoft.Maui.Controls;
using projectfinal.Models.projectfinal.Models;





namespace projectfinal.ViewModels
{
    public class UserListViewModel : BaseViewModel
    {
        private readonly DatabaseService _dbService;
        public ObservableCollection<User> Users { get; set; }
        public ICommand LogoutCommand { get; }

        public UserListViewModel(DatabaseService dbService)
        {
            _dbService = dbService;
            LogoutCommand = new Command(OnLogout);
            LoadUsers();
        }

        private void LoadUsers()
        {
            try
            {
                var usersList = _dbService.GetUsers();
                Users = new ObservableCollection<User>(usersList);
            }
            catch (System.Exception)
            {
                // Manejo de errores (por ejemplo, registrar en log)
            }
        }

        private async void OnLogout()
        {
            Preferences.Default.Remove("Username");
            Preferences.Default.Remove("Password");
            await Shell.Current.GoToAsync("login");
        }
    }
}