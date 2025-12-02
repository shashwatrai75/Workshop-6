
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Task 1: Expression-Bodied Members ===\n");

        var r1 = new Rectangle(10, 7);
        var r2 = new Rectangle(5.5, 3);
        var r3 = new Rectangle(8.4, 6.2);

        r1.Display();
        r2.Display();
        r3.Display();

        Console.WriteLine("Task 1 Completed Successfully!");
        Console.ReadKey();
    }
}