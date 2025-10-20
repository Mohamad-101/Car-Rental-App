using System.Collections.ObjectModel;

namespace CarRentalWPF
{
    public class ViewModel
    {
        // Collection of available cars
        public ObservableCollection<Car> AvailableCars { get; set; }

        public ViewModel()
        {
            // Initialize the collection and add cars
            AvailableCars = new ObservableCollection<Car>
            {
                new Car("C001", "Toyota Corolla", "Sedan", 50),
                new Car("C002", "Honda Civic", "Sedan", 55),
                new Car("C003", "Ford Mustang", "Sports", 120),
                new Car("C004", "Tesla Model 3", "Electric", 90)
            };
        }
    }
}
