using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        // Aggregation
        var sales = new List<CashierSales>
        {
            new CashierSales { CashierName = "Ram", Sales = 28000 },
            new CashierSales { CashierName = "Sita", Sales = 35000 },
            new CashierSales { CashierName = "Hari", Sales = 22000 }
        };

        Console.WriteLine("Total cashiers: " + sales.Count);
        Console.WriteLine("Total sales: Rs. " + sales.Sum(s => s.Sales));
        Console.WriteLine("Highest sales: Rs. " + sales.Max(s => s.Sales));
        Console.WriteLine("Lowest sales: Rs. " + sales.Min(s => s.Sales));
        Console.WriteLine("Average sales: Rs. " + sales.Average(s => s.Sales).ToString("F2"));
        Console.WriteLine();

        // Quantifiers
        var applicants = new List<Applicant>
        {
            new Applicant { Name = "Raj", Age = 17 },
            new Applicant { Name = "Priya", Age = 19 },
            new Applicant { Name = "Amit", Age = 20 }
        };
        Console.WriteLine("Any applicant under 18? " + applicants.Any(a => a.Age < 18));
        Console.WriteLine("Every applicant above 16? " + applicants.All(a => a.Age > 16));
        Console.WriteLine();

        // Element operators
        var songs = new List<Song>
        {
            new Song { Title = "Morning", Duration = 190 },
            new Song { Title = "Evening", Duration = 320 },
            new Song { Title = "Night", Duration = 480 }
        };
        Console.WriteLine("First song: " + songs.First().Title);
        Console.WriteLine("Last song: " + songs.Last().Title);
        Console.WriteLine("First song above 4 minutes: " + songs.First(s => s.Duration > 240).Title);
        Console.WriteLine("First song longer than 10 minutes: " + (songs.FirstOrDefault(s => s.Duration > 600)?.Title ?? "None"));
    }
}

class CashierSales { public string CashierName { get; set; } public double Sales { get; set; } }
class Applicant { public string Name { get; set; } public int Age { get; set; } }
class Song { public string Title { get; set; } public int Duration { get; set; } }