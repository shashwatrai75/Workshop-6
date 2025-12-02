public delegate int Calculate(int a, int b);

public class Program
{
    public static int Add(int x, int y)
    {
        return x + y;
    }

    public static int Subtract(int x, int y)
    {
        return x - y;
    }

    public static void Main()
    {
        Calculate calc;
        calc = Add;
        Console.WriteLine(calc(1, 2));

        calc = Subtract;
        Console.WriteLine(calc(10, 2));

        DiscountProgram.Discount();
    }
}
