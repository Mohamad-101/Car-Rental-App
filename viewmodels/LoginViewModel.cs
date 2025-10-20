using CarRentalApp;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace CarRentalWPF.ViewModels
{
    public class LoginViewModel : INotifyPropertyChanged
    {
        private string _username;
        private string _password;
        private string _loginMessage;

        public string Username
        {
            get { return _username; }
            set { _username = value; OnPropertyChanged(); }
        }

        public string Password
        {
            get { return _password; }
            set { _password = value; OnPropertyChanged(); }
        }

        public string LoginMessage
        {
            get { return _loginMessage; }
            set { _loginMessage = value; OnPropertyChanged(); }
        }

        public List<User> Users { get; set; }

        public LoginViewModel()
        {
            Users = new List<User>
            {
                new User("admin", "1234"),
                new User("user", "password")
            };
        }

        public bool Login()
        {
            foreach (var user in Users)
            {
                if (user.Username == Username && user.Password == Password)
                {
                    LoginMessage = "Login Successful!";
                    return true;
                }
            }
            LoginMessage = "Invalid Username or Password";
            return false;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
