namespace TriangleCalculator.Domain;

public class Triangle
{
    public static Triangle Create(decimal sideOne, decimal sideTwo, decimal sideThree)
    {
        if(sideOne == sideTwo && sideOne == sideThree)
            return new EquilateralTriangle();
        
        if(sideOne == sideTwo || sideOne == sideThree || sideTwo == sideThree)
            return new IsoscelesTriangle();

        return new ScaleneTriangle();       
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