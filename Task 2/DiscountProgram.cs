public delegate double DiscountStrategy(double price);

public class DiscountProgram
{
    public static double FestivalDiscount(double price) => price * 0.80;
    public static double SeasonalDiscount(double price) => price * 0.90;
    public static double NoDiscount(double price) => price;

    public static double CalculateFinalPrice(double originalPrice, DiscountStrategy strategy) =>
        strategy(originalPrice);

    public static void Discount()
    {
        double originalPrice = 5000;

        double festivalPrice = CalculateFinalPrice(originalPrice, FestivalDiscount);
        double seasonalPrice = CalculateFinalPrice(originalPrice, SeasonalDiscount);
        double noDiscount = CalculateFinalPrice(originalPrice, NoDiscount);
        double lambdaPrice = CalculateFinalPrice(originalPrice, p => p * 0.70);

        Console.WriteLine($"Festival price: {festivalPrice}");
        Console.WriteLine($"Seasonal price: {seasonalPrice}");
        Console.WriteLine($"No discount price: {noDiscount}");
        Console.WriteLine($"30% discount (lambda): {lambdaPrice}");
    }
}
