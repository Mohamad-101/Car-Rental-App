using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input; // Required for KeyDown event
using System.Windows.Media.Animation;
using Newtonsoft.Json;

namespace CarRentalApp
{
    public partial class Login : Window
    {
        private string filePath = "users.json"; // Path to the JSON file

        public Login()
        {
            InitializeComponent();
            AnimateText(); // Start the animation when the window loads
        }

        private void AnimateText()
        {
            DoubleAnimation fadeInAnimation = new DoubleAnimation
            {
                From = 0.0,
                To = 1.0,
                Duration = TimeSpan.FromSeconds(1)
            };

            TitleText.BeginAnimation(OpacityProperty, fadeInAnimation);

            DoubleAnimation subtitleFadeIn = new DoubleAnimation
            {
                From = 0.0,
                To = 1.0,
                Duration = TimeSpan.FromSeconds(1),
                BeginTime = TimeSpan.FromSeconds(3) // Delay for subtitle
            };

            SubtitleText.BeginAnimation(OpacityProperty, subtitleFadeIn);
        }
        /// <summary>
        /// Loads users from the JSON file.
        /// </summary>
        /// 
        private List<LoginUser> LoadUsers()
        {
            if (!File.Exists(filePath))
                return new List<LoginUser>();

            string jsonData = File.ReadAllText(filePath);
            return JsonConvert.DeserializeObject<List<LoginUser>>(jsonData) ?? new List<LoginUser>();
        }

        /// <summary>
        /// Saves users to the JSON file.
        /// </summary>
        private void SaveUsers(List<LoginUser> users)
        {
            string jsonData = JsonConvert.SerializeObject(users, Formatting.Indented);
            File.WriteAllText(filePath, jsonData);
        }

        /// <summary>
        /// Handles the Login button click event.
        /// </summary>
        private void Button_Click(object sender, RoutedEventArgs e) // Login button
        {
            string username = UsernameTextBox.Text.Trim();
            string password = PasswordBox.Password.Trim();

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter both username and password.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            List<LoginUser> users = LoadUsers();
            LoginUser user = users.FirstOrDefault(u => u.Username == username && u.Password == password);

            if (user != null)
            {
                if (user.Username == "admin" && user.Password == "123")
                {
                    MessageBox.Show("Login Successful!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    AdminWindow adminWindow = new AdminWindow();
                    adminWindow.Show();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Login Successful!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    MainWindow mainWindow = new MainWindow();
                    mainWindow.Show();
                    this.Close();
                }
            }
            else
            {
                MessageBox.Show("Invalid Username or Password", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Handles the Register button click event.
        /// </summary>
        private void Button_Click_1(object sender, RoutedEventArgs e) // Register button
        {
            string username = UsernameTextBox.Text.Trim();
            string password = PasswordBox.Password.Trim();

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Both username and password are required!", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            List<LoginUser> users = LoadUsers();

            if (users.Any(u => u.Username == username))
            {
                MessageBox.Show("Username already exists!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            LoginUser newUser = new LoginUser { Username = username, Password = password };
            users.Add(newUser);
            SaveUsers(users);

            MessageBox.Show("Registration Successful!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        /// <summary>
        /// Handles the Enter key press after the username input to move to the password box.
        /// </summary>
        private void UsernameTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                // Move focus to the PasswordBox when Enter is pressed
                PasswordBox.Focus();
            }
        }

        /// <summary>
        /// Handles the Enter key press after the password input to log in.
        /// </summary>
        private void PasswordBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                // Trigger login when Enter is pressed
                Button_Click(sender, e);
            }
        }

        /// <summary>
        /// Handles the Close button click event.
        /// </summary>
        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close(); // Close the login window
        }
    }

    /// <summary>
    /// Represents a LoginUser to avoid conflicts with existing User class.
    /// </summary>
    public class LoginUser
    {
        public string Username { get; set; }
        public string Password { get; set; } // Store securely (use hashing in a real app)
    }
}