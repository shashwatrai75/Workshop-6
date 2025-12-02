using System;
using System.Linq;

class Program
{
    static void ProcessNumbers(int[] numbers, Func<int, bool> condition)
    {
        var result = numbers.Where(condition);
        Console.WriteLine(string.Join(" ", result));
    }

    static void Main()
    {
        int[] numbers = { 3, 6, 9, 12, 15, 18, 21 };

        Console.WriteLine("Only even numbers:");
        ProcessNumbers(numbers, n => n % 2 == 0);

        Console.WriteLine("\nOnly numbers greater than 10:");
        ProcessNumbers(numbers, n => n > 10);
    }
}