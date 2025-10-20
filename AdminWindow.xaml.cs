using Newtonsoft.Json;
using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Microsoft.Win32;  // For file dialog to select images

namespace CarRentalApp
{
    public partial class AdminWindow : Window
    {
        private ObservableCollection<Car> carList;
        private string carsFilePath = "C:\\Users\\acer\\Desktop\\CarRentalApp\\Cars.json";
        private string selectedImagePath;  // Store the selected image path

        public AdminWindow()
        {
            InitializeComponent();
            LoadCarsFromFile();
            InitializePlaceholders();
        }

        private void LoadCarsFromFile()
        {
            if (File.Exists(carsFilePath))
            {
                string jsonContent = File.ReadAllText(carsFilePath);
                carList = JsonConvert.DeserializeObject<ObservableCollection<Car>>(jsonContent) ?? new ObservableCollection<Car>();
            }
            else
            {
                carList = new ObservableCollection<Car>();
            }

            dgCars.ItemsSource = carList;
        }

        private void SaveCarsToFile()
        {
            string jsonContent = JsonConvert.SerializeObject(carList, Formatting.Indented);
            File.WriteAllText(carsFilePath, jsonContent);
        }

        private void BtnAddCar_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtcarid.Text) || txtcarid.Text == "Enter car ID" ||
                string.IsNullOrWhiteSpace(txtname.Text) || txtname.Text == "Enter car name" ||
                string.IsNullOrWhiteSpace(txtType.Text) || txtType.Text == "Enter car type" ||
                string.IsNullOrWhiteSpace(txtPrice.Text) || txtPrice.Text == "Enter car price")
            {
                MessageBox.Show("Please fill in all the details before adding a car.", "Missing Information", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!decimal.TryParse(txtPrice.Text, out decimal price))
            {
                MessageBox.Show("Invalid price format. Please enter a valid number.", "Invalid Input", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Create a new car with the selected image path
            Car newCar = new Car(txtcarid.Text, txtname.Text, txtType.Text, price, selectedImagePath);

            carList.Add(newCar);
            SaveCarsToFile();

            txtcarid.Clear();
            txtname.Clear();
            txtType.Clear();
            txtPrice.Clear();
            imgCar.Source = null;  // Clear the image preview after adding

            MessageBox.Show("Car added successfully and saved to file!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnDeleteCar_Click(object sender, RoutedEventArgs e)
        {
            if (dgCars.SelectedItem is Car selectedCar)
            {
                var result = MessageBox.Show("Are you sure you want to delete this car?", "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (result == MessageBoxResult.Yes)
                {
                    carList.Remove(selectedCar);
                    SaveCarsToFile();
                    MessageBox.Show("Car deleted successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            else
            {
                MessageBox.Show("Please select a car to delete.", "No Car Selected", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void TxtSearchModel_TextChanged(object sender, TextChangedEventArgs e)
        {
            string searchTerm = txtSearchModel.Text.ToLower();
            var filteredCars = carList.Where(car => car.name.ToLower().Contains(searchTerm)).ToList();
            dgCars.ItemsSource = new ObservableCollection<Car>(filteredCars);
        }

        private void CmbCarType_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            string selectedCarType = (cmbCarType.SelectedItem as ComboBoxItem)?.Content.ToString();
            if (selectedCarType == "All")
            {
                dgCars.ItemsSource = carList;
            }
            else
            {
                var filteredCars = carList.Where(car => car.type.Equals(selectedCarType, StringComparison.OrdinalIgnoreCase)).ToList();
                dgCars.ItemsSource = new ObservableCollection<Car>(filteredCars);
            }
        }

        private void dgCars_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgCars.SelectedItem is Car selectedCar)
            {
                if (!string.IsNullOrEmpty(selectedCar.ImagePath))
                {
                    imgCar.Source = new BitmapImage(new Uri(selectedCar.ImagePath, UriKind.RelativeOrAbsolute));  // Display car image from file path
                }
                else
                {
                    imgCar.Source = null;  // No image available
                }
                // Display other details of the selected car if necessary
            }
        }

        private void BtnSelectCarImage_Click(object sender, RoutedEventArgs e)
        {
            // Open file dialog to select an image
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif;*.tiff"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                selectedImagePath = openFileDialog.FileName;

                // Display the selected image in the preview
                imgCar.Source = new BitmapImage(new Uri(selectedImagePath));
            }
        }

        private void InitializePlaceholders()
        {
            SetPlaceholder(txtcarid, "Enter car ID");
            SetPlaceholder(txtname, "Enter car name");
            SetPlaceholder(txtType, "Enter car type");
            SetPlaceholder(txtPrice, "Enter car price");
        }

        private void SetPlaceholder(TextBox textBox, string placeholder)
        {
            textBox.Text = placeholder;
            textBox.Foreground = new SolidColorBrush(Colors.Gray);

            textBox.GotFocus += (s, e) =>
            {
                if (textBox.Text == placeholder)
                {
                    textBox.Clear();
                    textBox.Foreground = new SolidColorBrush(Colors.Black);
                }
            };

            textBox.LostFocus += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(textBox.Text))
                {
                    textBox.Text = placeholder;
                    textBox.Foreground = new SolidColorBrush(Colors.Gray);
                }
            };
        }

        private void BackToLogin_Click(object sender, RoutedEventArgs e)
        {
            Login loginWindow = new Login();
            loginWindow.Show(); // Show the login window
            this.Close(); // Close the main window
        }
    }
}
