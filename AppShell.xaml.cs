using Microsoft.Maui.Controls;
using projectfinal.Views;



namespace projectfinal
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            // Se registran las rutas para la navegación:
            Routing.RegisterRoute("intro", typeof(Views.IntroPage));
            Routing.RegisterRoute("login", typeof(Views.LoginPage));
            Routing.RegisterRoute("userlist", typeof(Views.UserListPage));
            Routing.RegisterRoute("registration", typeof(Views.RegistrationPage));
            Routing.RegisterRoute("profile", typeof(Views.ProfileReviewPage));
        }
    }
}
