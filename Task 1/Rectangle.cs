// Rectangle.cs
using System;

public class Rectangle
{
    public double Width { get; set; }
    public double Height { get; set; }

    // Constructor using expression-bodied syntax
    public Rectangle(double width, double height) => (Width, Height) = (width, height);

    // Expression-bodied read-only properties
    public double Area => Width * Height;
    public double Perimeter => 2 * (Width + Height);

    // Expression-bodied method
    public void Display() =>
        Console.WriteLine($"Width: {Width}\nHeight: {Height}\nArea: {Area:F2}\nPerimeter: {Perimeter:F2}\n");
}