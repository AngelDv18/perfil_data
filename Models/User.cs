using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQLite;
using projectfinal.Models;
using projectfinal.Services;




namespace projectfinal.Models
{
    using SQLite;

    namespace projectfinal.Models
    {
        public class User
        {
            [PrimaryKey, AutoIncrement]
            public int Id { get; set; }

            [MaxLength(100)]
            public string Username { get; set; }

            public string Password { get; set; }

            public string FullName { get; set; }

            public int YearOfBirth { get; set; }

            public string Email { get; set; }

            // Ruta o nombre de la imagen de perfil
            public string ProfileImage { get; set; } = "profile.png";
        }
    }

}
