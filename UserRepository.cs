using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Linq;

namespace SocketServer
{
    public class User
    {
        public string username { get; set; }
        public string password { get; set; }
    }

    public class UserRepository
    {
        private static UserRepository _instance;
        private static readonly object _lock = new object();
        private List<User> _users;
        private readonly string _filePath = "users.json";

        private UserRepository()
        {
            LoadUsers();
        }

        public static UserRepository Instance
        {
            get
            {
                lock (_lock)
                {
                    if (_instance == null)
                    {
                        _instance = new UserRepository();
                    }
                    return _instance;
                }
            }
        }

        private void LoadUsers()
        {
            if (!File.Exists(_filePath))
            {
                // Create default users as per requirement
                _users = new List<User>
                {
                    new User { username = "nntu", password = "56789" },
                    new User { username = "AdTekDev", password = "56789" }
                };
                SaveUsers();
            }
            else
            {
                string json = File.ReadAllText(_filePath);
                _users = JsonSerializer.Deserialize<List<User>>(json);
            }
        }

        private void SaveUsers()
        {
            string json = JsonSerializer.Serialize(_users, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_filePath, json);
        }

        public bool Validate(string username, string password)
        {
            return _users.Any(u => u.username == username && u.password == password);
        }

        public User GetUser(string username)
        {
            return _users.FirstOrDefault(u => u.username == username);
        }
    }
}
