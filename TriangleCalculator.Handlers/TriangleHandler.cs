namespace TriangleCalculator.Handlers;

public class TriangleHandler(IConsole console)
{
    public void Handle()
    {
        throw new NotImplementedException();
    }
}

public interface IConsole
{
    void WriteLine(string message);
    string GetTriangleLineLength();
}
