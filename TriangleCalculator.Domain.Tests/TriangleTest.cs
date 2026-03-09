using AutoFixture;
using Shouldly;

namespace TriangleCalculator.Domain.Tests;

public class TriangleTest
{
    private readonly Fixture _fixture = new();
    
    [Fact]
    public void ReturnEquilateralTringleIfAllSidesAreEqual()
    {
        var sideLength = _fixture.Create<decimal>();
        
        var triangle = Triangle.Create(sideLength, sideLength, sideLength);
        
        triangle.ShouldBeOfType<EquilateralTriangle>();
    }
    
    [Fact]
    public void ReturnIsoscelesTriangleIfTwoSidesAreEqual()
    {
        var sideLength = _fixture.Create<decimal>();
        var thirdSideLength = _fixture.CreateDecimal(1, sideLength * 2);
        
        var triangle = Triangle.Create(sideLength, sideLength, thirdSideLength);
        
        triangle.ShouldBeOfType<IsoscelesTriangle>();
    }
    
    [Fact]
    public void ReturnScaleneTriangleIfAllSidesAreDifferent()
    {
        var firstSideLength = _fixture.Create<decimal>();
        var secondSideLength = _fixture.Create<decimal>();
        var thirdSideLength = _fixture.CreateDecimal(1, firstSideLength + secondSideLength);
        
        var triangle = Triangle.Create(firstSideLength, secondSideLength, thirdSideLength);
        
        triangle.ShouldBeOfType<ScaleneTriangle>();
    }
}