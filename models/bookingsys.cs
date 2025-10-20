using CarRentalWPF;
using System.Collections.Generic;
using System.Windows;
using System;

public class BookingSystem
{
    private List<Car> cars = new List<Car>();
    private List<Customer> customers = new List<Customer>();
    private List<Booking> bookings = new List<Booking>();

    public List<Customer> Customers => customers; // Add this property

    public void AddCar(Car car)
    {
        cars.Add(car);
    }

    public void AddCustomer(Customer customer)
    {
        customers.Add(customer);
    }

    public List<Car> SearchCars(string model = null, string type = null)
    {
        return cars.FindAll(c =>
        (string.IsNullOrEmpty(model) || c.name.IndexOf(model, StringComparison.OrdinalIgnoreCase) >= 0) &&
        (string.IsNullOrEmpty(type) || c.type.IndexOf(type, StringComparison.OrdinalIgnoreCase) >= 0)
    );
    }

    public Booking BookCar(Customer customer, Car car, DateTime rentalDate, DateTime returnDate)
    {
        if (car.avlbl)
        {
            var booking = new Booking(Guid.NewGuid().ToString(), customer, car, rentalDate, returnDate);
            booking.ConfirmBooking();
            bookings.Add(booking);
            return booking;
        }
        else
        {
            MessageBox.Show("Car not available for booking.");
            return null;
        }
    }

    public void ReturnCar(Booking booking)
    {
        booking.CancelBooking();
        bookings.Remove(booking);
    }

    internal void AddCar(string cFile)
    {
        throw new NotImplementedException();
    }
}