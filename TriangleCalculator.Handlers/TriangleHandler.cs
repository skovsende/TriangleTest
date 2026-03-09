namespace TriangleCalculator.Handlers;

public class TriangleHandler(IConsole console)
{
    public void Handle()
    {
        var sideOneLength = console.GetTriangleLineLength();
        var sideTwoLength = console.GetTriangleLineLength();
        var sideThreeLength = console.GetTriangleLineLength();

        if (sideOneLength == sideTwoLength && sideOneLength == sideThreeLength)
        {
            console.WriteEquilateral();
            return;           
        }

        if (sideOneLength == sideTwoLength || sideOneLength == sideThreeLength || sideTwoLength == sideThreeLength)
        {
            console.WriteIsosceles();
            return;
        }

        console.WriteScalene();
    }
}

public interface IConsole
{
    decimal GetTriangleLineLength();
    void WriteEquilateral();
    void WriteIsosceles();
    void WriteScalene();
}
