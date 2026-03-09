using TriangleCalculator.Domain;

namespace TriangleCalculator.Handlers;

public class TriangleHandler(IConsole console)
{
    public void Handle()
    {
        var sideOneLength = console.GetTriangleLineLength();
        var sideTwoLength = console.GetTriangleLineLength();
        var sideThreeLength = console.GetTriangleLineLength();

        var (triangle, error) = Triangle.Create(sideOneLength, sideTwoLength, sideThreeLength);

        if(error != null)
            console.WriteError(error);       
        
        switch (triangle)
        {
            case EquilateralTriangle:
                console.WriteEquilateral();
                return;
            case IsoscelesTriangle:
                console.WriteIsosceles();
                return;
            case ScaleneTriangle:
                console.WriteScalene();
                break;
        }
    }
}

public interface IConsole
{
    decimal GetTriangleLineLength();
    void WriteEquilateral();
    void WriteIsosceles();
    void WriteScalene();
    void WriteError(string error);
}
