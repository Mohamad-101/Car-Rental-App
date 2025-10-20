using CarRentalWPF;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using Newtonsoft.Json;
using System.IO;


namespace CarRentalApp
{
    public partial class MainWindow : Window
    {
        private BookingSystem bookingSystem;

      //  private Dictionary<string, string> countryCodes;
        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;
            bookingSystem = new BookingSystem();
            initializecars();
            RefreshCarList();
        }
        private string CFile = "C:\\Users\\acer\\Desktop\\CarRentalApp\\Cars.json";
        public void initializecars()
        {
            /* bookingSystem.AddCar(new Car("C001", "Toyota Camry", "Sedan", 50, "C:\\Users\\acer\\Desktop\\CarRentalApp\\Images\\front-left-side-47.jpg"));
             bookingSystem.AddCar(new Car("C002", "Ford Mustang", "Sports", 100, "C:\\Users\\acer\\Desktop\\CarRentalApp\\Images\\Mustang GTD on Track 4.jpg"));
             bookingSystem.AddCar(new Car("C003", "Honda CR-V", "SUV", 70, "Images/honda_crv.jpg"));
             bookingSystem.AddCar(new Car("C004", "Tesla Model S", "Electric", 120, "Images/tesla_model_s.jpg"));
             bookingSystem.AddCar(new Car("C005", "BMW X5", "SUV", 90, "Images/bmw_x5.jpg"));
             bookingSystem.AddCar(new Car("C006", "Audi A4", "Sedan", 60, "Images/audi_a4.jpg"));
             bookingSystem.AddCar(new Car("C007", "Chevrolet Corvette", "Sports", 150, "Images/chevrolet_corvette.jpg"));
             bookingSystem.AddCar(new Car("C008", "Jeep Wrangler", "SUV", 80, "Images/jeep_wrangler.jpg"));
             bookingSystem.AddCar(new Car("C009", "Hyundai Sonata", "Sedan", 55, "Images/hyundai_sonata.jpg"));
             bookingSystem.AddCar(new Car("C010", "Porsche 911", "Sports", 200, "Images/porsche_911.jpg"));*/
            if (File.Exists(CFile))
            {
                try
                {
                    // Read the JSON file
                    string jsonContent = File.ReadAllText(CFile);

                    // Deserialize the JSON to a list of cars
                    List<Car> cars = JsonConvert.DeserializeObject<List<Car>>(jsonContent);

                    // Add the cars to the booking system
                    foreach (Car car in cars)
                    {
                        bookingSystem.AddCar(car);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error reading the Cars.json file: {ex.Message}");
                }
            }
            else
            {
                MessageBox.Show($"File {CFile} not found.");
            }

        }


        private void RefreshCarList(string name = null, string type = null)
        {
            List<Car> searchResults = bookingSystem.SearchCars(name, type);
            dgCars.ItemsSource = searchResults;
        }
        private void txtSearchModel_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void cmbCarType_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            string name = txtSearchModel.Text;
            string type = (cmbCarType.SelectedItem as ComboBoxItem)?.Content.ToString();

            if (type == "All")
            {
                type = null;
            }

            RefreshCarList(name, type);
        }

        private void BtnSearch_Click(object sender, RoutedEventArgs e)
        {
            string name = txtSearchModel.Text;
            string type = (cmbCarType.SelectedItem as ComboBoxItem)?.Content.ToString();

            if (type == "All")
            {
                type = null;
            }

            RefreshCarList(name, type);
        }

        private void BtnBookCar_Click(object sender, RoutedEventArgs e)
        {
            Car selectedCar = dgCars.SelectedItem as Car;

            if (selectedCar == null)
            {
                MessageBox.Show("Please select a car to book.");
                return;
            }

            string name = txtCustomerName.Text;
            string ageText = txtCustomerAge.Text;
            string licenseId = txtCustomerLicense.Text;
            string phoneText = txtCustomerPhone.Text;

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(ageText) ||
                string.IsNullOrWhiteSpace(licenseId) || string.IsNullOrWhiteSpace(phoneText))
            {
                MessageBox.Show("Please fill in all customer details.");
                return;
            }

            if (!int.TryParse(ageText, out int age) || age <= 0)
            {
                MessageBox.Show("Please enter a valid age.");
                return;
            }

            // Regex validation for phone number (and license if needed)
            if (!Regex.Match(phoneText, @"^\d{10}$").Success) // Example: 10-digit US phone number
            {
                MessageBox.Show("Please enter a valid 10-digit phone number.");
                return;
            }
            // ... Add regex validation for licenseId if required ...

            double phone;
            if (!double.TryParse(phoneText, out phone))
            {
                MessageBox.Show("Invalid Phone Number");
                return;
            }

            Customer customer = new Customer(name, age, licenseId, phone);

            // *** CORRECTLY get dates from DatePickers ***
            DateTime? rentalDate = dpRentalDate.SelectedDate;
            DateTime? returnDate = dpReturnDate.SelectedDate;

            if (rentalDate == null || returnDate == null)
            {
                MessageBox.Show("Please select both rental and return dates.");
                return;
            }

            if (returnDate <= rentalDate)
            {
                MessageBox.Show("Return date must be after rental date.");
                return;
            }

            // Calculate the rental duration using the *selected dates*
            TimeSpan rentalDuration = returnDate.Value - rentalDate.Value;
            int days = rentalDuration.Days;

            Booking booking = bookingSystem.BookCar(customer, selectedCar, rentalDate.Value, returnDate.Value);

            if (booking != null)
            {
                decimal totalCost = booking.CalculateTotalCost();
                string message = $"Booking confirmed for {customer.Name}. Total cost: {totalCost}";

                // *** ONLY ONE CALL TO MessageBox.Show() ***
                MessageBox.Show(message);  // This is the ONLY message box

                RefreshCarList(); // Call RefreshCarList *after* the message box is shown
            }

        }

        private void dgCars_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedCar = dgCars.SelectedItem as Car;

            if (selectedCar != null)
            {
               

                // Load image if available
                if (!string.IsNullOrEmpty(selectedCar.ImagePath))
                {
                    imgCar.Source = new BitmapImage(new Uri(selectedCar.ImagePath, UriKind.RelativeOrAbsolute));
                }
                else
                {
                    imgCar.Source = null; // Remove image if no path is set
                }
            }
        }
        private void BackToLogin_Click(object sender, RoutedEventArgs e)
        {
            Login loginWindow = new Login();
            loginWindow.Show(); // Show the login window
            this.Close(); // Close the main window
        }


        private void DataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
    }
}