namespace TriangleCalculator.Domain;

public class Triangle
{
    public static (Triangle? triangle, string? error) Create(decimal sideOne, decimal sideTwo, decimal sideThree)
    {
        if(sideOne <= 0)
            return (null, "First side must be a positive number");
        
        if(sideTwo <= 0)
            return (null, "Second side must be a positive number");
        
        if(sideThree <= 0)
            return (null, "Third side must be a positive number");
        
        if(sideOne + sideTwo <= sideThree || sideOne + sideThree <= sideTwo || sideTwo + sideThree <= sideOne)
            return (null, "Impossible triangle shape. Longest side must be shorter than the sum of the other two sides");       
        
        if(sideOne == sideTwo && sideOne == sideThree)
            return (new EquilateralTriangle(), null);
        
        if(sideOne == sideTwo || sideOne == sideThree || sideTwo == sideThree)
            return (new IsoscelesTriangle(), null);

        return (new ScaleneTriangle(), null);       
    }
}

public class EquilateralTriangle : Triangle
{
}

public class IsoscelesTriangle : Triangle
{
}

public class ScaleneTriangle : Triangle
{
}