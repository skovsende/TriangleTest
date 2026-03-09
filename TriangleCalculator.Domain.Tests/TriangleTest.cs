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
        
        var (triangle, _) = Triangle.Create(sideLength, sideLength, sideLength);
        
        triangle.ShouldBeOfType<EquilateralTriangle>();
    }
    
    [Fact]
    public void ReturnIsoscelesTriangleIfTwoSidesAreEqual()
    {
        var sideLength = _fixture.Create<decimal>();
        var thirdSideLength = _fixture.CreateDecimal(1, sideLength * 2);
        
        var (triangle, _) = Triangle.Create(sideLength, sideLength, thirdSideLength);
        
        triangle.ShouldBeOfType<IsoscelesTriangle>();
    }
    
    [Fact]
    public void ReturnScaleneTriangleIfAllSidesAreDifferent()
    {
        var firstSideLength = _fixture.Create<decimal>();
        var secondSideLength = _fixture.Create<decimal>();
        var thirdSideLength = _fixture.CreateDecimal(1, firstSideLength + secondSideLength - 0.01m);
        
        var (triangle, _) = Triangle.Create(firstSideLength, secondSideLength, thirdSideLength);
        
        triangle.ShouldBeOfType<ScaleneTriangle>();
    }
    
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void ReturnErrorIfFirstSideIsZeroOrLess(decimal sideLength)
    {
        var (_, error) = Triangle.Create(sideLength, _fixture.Create<decimal>(), _fixture.Create<decimal>());
        
        error.ShouldBe("First side must be a positive number");
    }   
    
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void ReturnErrorIfSecondSideIsZeroOrLess(decimal sideLength)
    {
        var (_, error) = Triangle.Create(_fixture.Create<decimal>(), sideLength, _fixture.Create<decimal>());
        
        error.ShouldBe("Second side must be a positive number");
    }   
    
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void ReturnErrorIfThirdSideIsZeroOrLess(decimal sideLength)
    {
        var (_, error) = Triangle.Create(_fixture.Create<decimal>(), _fixture.Create<decimal>(), sideLength);
        
        error.ShouldBe("Third side must be a positive number");
    }   
    
    
    [Theory]
    [InlineData(1, 1, 3)]
    [InlineData(1, 3, 1)]
    [InlineData(3, 1, 1)]   
    [InlineData(1, 1, 2)]
    [InlineData(1, 2, 1)]
    [InlineData(2, 1, 1)]   
    public void ReturnErrorIfLongestSideIsLongerThanOtherTwoSides(
        decimal firstSideLength, decimal secondSideLength, decimal thirdSideLength)
    {
        var (_, error) = Triangle.Create(firstSideLength, secondSideLength, thirdSideLength);
        
        error.ShouldBe("Impossible triangle shape. Longest side must be shorter than the sum of the other two sides");
    }   
}