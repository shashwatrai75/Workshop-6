using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        // Selecting / Projection
        List<int> nums = new List<int> { 1, 2, 3, 4, 5 };
        var squared = nums.Select(x => x * x).ToList();
        Console.WriteLine("Squared numbers: " + string.Join(", ", squared));

        // Filtering (Where)
        List<Book> books = new List<Book>
        {
            new Book { Title = "C# Programming", Price = 1500 },
            new Book { Title = "Basic Java", Price = 800 },
            new Book { Title = "Advanced .NET", Price = 2200 }
        };
        var premium = books.Where(b => b.Price > 1000).ToList();
        Console.WriteLine("\nPremium books (above Rs. 1000):");
        foreach (var b in premium) Console.WriteLine(b.Title + " - Rs. " + b.Price);

        // Sorting
        List<Student> students = new List<Student>
        {
            new Student { Name = "Ramesh" },
            new Student { Name = "Aasha" },
            new Student { Name = "Suman" }
        };
        var sorted = students.OrderBy(s => s.Name).ToList();
        Console.WriteLine("\nStudents sorted alphabetically:");
        foreach (var s in sorted) Console.WriteLine(s.Name);
    }
}

class Book
{
    public string Title { get; set; }
    public double Price { get; set; }
}

class Student
{
    public string Name { get; set; }
}