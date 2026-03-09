using AutoFixture;
using Moq;
using TriangleCalculator.Domain.Tests;

namespace TriangleCalculator.Handlers.Tests;

public class TriangleHandlerTest
{
    private readonly Fixture _fixture = new();
    private readonly Mock<IConsole> _console;
    private readonly TriangleHandler _handler;

    public TriangleHandlerTest()
    {
        _console = new Mock<IConsole>();
        _handler = new TriangleHandler(_console.Object);
    }
    
    [Fact]
    public void ReturnEquilateralTringleIfAllSidesAreEqual()
    {
        var sideLength = _fixture.Create<decimal>();
        
        _console.Setup(c => c.GetTriangleLineLength()).Returns(sideLength);
        
        _handler.Handle();
        
        _console.Verify(c => c.WriteEquilateral(), Times.Once);
        _console.Verify(c => c.WriteIsosceles(), Times.Never);       
        _console.Verify(c => c.WriteScalene(), Times.Never);      
    }
    
    [Theory]
    [InlineData(2, 2, 3)]
    [InlineData(2, 3, 2)]
    [InlineData(3, 2, 2)]
    public void ReturnIsoscelesTringleIfTwoSidesAreEqual(
        decimal firstSideLength, decimal secondSideLength, decimal thirdSideLength)
    {
        _console.SetupSequence(c => c.GetTriangleLineLength())
            .Returns(firstSideLength)
            .Returns(secondSideLength)
            .Returns(thirdSideLength);
        
        _handler.Handle();
        
        _console.Verify(c => c.WriteIsosceles(), Times.Once);
        _console.Verify(c => c.WriteEquilateral(), Times.Never);       
        _console.Verify(c => c.WriteScalene(), Times.Never);      
    }
    
    [Theory]
    [InlineData(2, 3, 4)]
    public void ReturnScaleneTringleIfNoSidesAreEqual(
        decimal firstSideLength, decimal secondSideLength, decimal thirdSideLength)
    {
        _console.SetupSequence(c => c.GetTriangleLineLength())
            .Returns(firstSideLength)
            .Returns(secondSideLength)
            .Returns(thirdSideLength);
        
        _handler.Handle();
        
        _console.Verify(c => c.WriteScalene(), Times.Once);
        _console.Verify(c => c.WriteIsosceles(), Times.Never);       
        _console.Verify(c => c.WriteEquilateral(), Times.Never);     
    }

    [Fact]
    public void ReturnErrorIfPresent()
    {
        _console.Setup(x => x.GetTriangleLineLength())
            .Returns(0m);
        
        _handler.Handle();
        
        _console.Verify(x => x.WriteError("First side must be a positive number"), Times.Once);
        _console.Verify(c => c.WriteEquilateral(), Times.Never);     
        _console.Verify(c => c.WriteIsosceles(), Times.Never);
        _console.Verify(c => c.WriteScalene(), Times.Never);     
    }
}