using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        var bookings = new List<TourBooking>
        {
            new TourBooking { CustomerName = "Anil", Destination = "Pokhara", Price = 8000, DurationInDays = 3, IsInternational = false },
            new TourBooking { CustomerName = "Sita", Destination = "Thailand", Price = 48000, DurationInDays = 7, IsInternational = true },
            new TourBooking { CustomerName = "Ram", Destination = "Lumbini", Price = 13000, DurationInDays = 5, IsInternational = false },
            new TourBooking { CustomerName = "Gita", Destination = "Dubai", Price = 92000, DurationInDays = 6, IsInternational = true },
            new TourBooking { CustomerName = "Hari", Destination = "Chitwan", Price = 16000, DurationInDays = 6, IsInternational = false }
        };

        var result = bookings
            .Where(t => t.Price > 10000 && t.DurationInDays > 4)
            .Select(t => new
            {
                CustomerName = t.CustomerName,
                Destination = t.Destination,
                Category = t.IsInternational ? "International" : "Domestic",
                Price = t.Price
            })
            .OrderBy(t => t.Category)
            .ThenBy(t => t.Price)
            .ToList();

        Console.WriteLine("Customer Name    Destination      Category       Price");
        Console.WriteLine("-------------------------------------------------------");
        foreach (var item in result)
        {
            Console.WriteLine($"{item.CustomerName,-16} {item.Destination,-16} {item.Category,-14} Rs. {item.Price,8}");
        }
    }
}

class TourBooking
{
    public string CustomerName { get; set; }
    public string Destination { get; set; }
    public double Price { get; set; }
    public int DurationInDays { get; set; }
    public bool IsInternational { get; set; }
}