using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using projectfinal.Models;
using projectfinal.Services;
using projectfinal.Models.projectfinal.Models;



namespace projectfinal.Services
{
    public class DatabaseService
    {
        private SQLiteConnection _database;
        private static readonly object _locker = new object();

        public DatabaseService(string dbPath)
        {
            _database = new SQLiteConnection(dbPath);
            _database.CreateTable<User>();
        }

        public void AddUser(User user)
        {
            lock (_locker)
            {
                _database.Insert(user);
            }
        }

        public List<User> GetUsers()
        {
            lock (_locker)
            {
                return _database.Table<User>().ToList();
            }
        }

        public User GetUserByUsername(string username)
        {
            lock (_locker)
            {
                return _database.Table<User>().FirstOrDefault(u => u.Username == username);
            }
        }
    }
}

