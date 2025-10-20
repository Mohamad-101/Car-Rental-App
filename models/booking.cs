using CarRentalWPF;
using System.Windows;
using System;

public class Booking
{
    public string bookingnumber { get; set; }
    public Customer Customer { get; set; }
    public Car Car { get; set; }
    public DateTime RentalDate { get; set; }
    public DateTime ReturnDate { get; set; }

    public Booking(string bookingID, Customer customer, Car car, DateTime rentalDate, DateTime returnDate)
    {
        bookingnumber = bookingID;
        Customer = customer;
        Car = car;
        RentalDate = rentalDate;
        ReturnDate = returnDate;
    }

    public void ConfirmBooking()
    {
        Car.available(false);
        MessageBox.Show($"Booking confirmed for {Customer.Name} with car ID {Car.carid}");
    }

    public void CancelBooking()
    {
        Car.available(true);
        MessageBox.Show($"Booking cancelled for {Customer.Name} with car ID {Car.carid}");
    }

    public decimal CalculateTotalCost()
    {
        TimeSpan rentalDuration = ReturnDate - RentalDate;
        int days = rentalDuration.Days;
        return days * Car.price;
    }
}