using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Maui.Storage;
using projectfinal.Models;
using projectfinal.Models.projectfinal.Models;
using projectfinal.Services;
using Microsoft.Maui.Controls;
using projectfinal.ViewModels;
using System.Windows.Input;

namespace projectfinal.ViewModels
{
    public class ProfileReviewViewModel : BaseViewModel
    {
        private readonly DatabaseService _dbService;
        private User _currentUser;

        public ICommand LogoutCommand { get; }

        public User CurrentUser
        {
            get => _currentUser;
            set { _currentUser = value; OnPropertyChanged(); }
        }

        public ProfileReviewViewModel(DatabaseService dbService)
        {
            _dbService = dbService;
            LogoutCommand = new Command(OnLogout);
            LoadCurrentUser();
        }

        private async void OnLogout()
        {
            Preferences.Default.Remove("Username");
            Preferences.Default.Remove("Password");
            await Shell.Current.GoToAsync("login");
        }

        private void LoadCurrentUser()
        {
            var username = Preferences.Default.Get("Username", "");
            if (!string.IsNullOrEmpty(username))
            {
                CurrentUser = _dbService.GetUserByUsername(username);
            }
        }

      
    }

}
