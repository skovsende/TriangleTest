using TriangleCalculator.Handlers;

namespace TriangleCalculator;

public class SimpleConsole : IConsole
{
    public decimal GetTriangleLineLength()
    {
        Console.Write("Enter the length of a side: ");
        return decimal.Parse(Console.ReadLine() ?? "0");
    }

    public void WriteEquilateral()
    {
        Console.WriteLine("Triangle is Equilateral");
    }

    public void WriteIsosceles()
    {
        Console.WriteLine("Triangle is Isosceles");       
    }

    public void WriteScalene()
    {
        Console.WriteLine("Triangle is Scalene");
    }

    public void WriteError(string error)
    {
        Console.WriteLine(error);      
    }
}