using Turist.Domain.Graph;
using Xunit;

namespace Turist.Tests.Domain.Graph;

public class WeightTests
{
    [Fact]
    public void AdditiveIdentity_IsZero()
    {
        Assert.Equal(0.0, Weight.AdditiveIdentity.Cost);
    }

    [Fact]
    public void Addition_SumsCosts()
    {
        var sum = new Weight(1.5) + new Weight(2.5);
        Assert.Equal(4.0, sum.Cost);
    }

    [Fact]
    public void Addition_IsAssociative()
    {
        var a = new Weight(1);
        var b = new Weight(2);
        var c = new Weight(3);

        Assert.Equal((a + b) + c, a + (b + c));
    }

    [Fact]
    public void Addition_WithIdentity_ReturnsSameCost()
    {
        var w = new Weight(7.5);
        var sum = w + Weight.AdditiveIdentity;
        Assert.Equal(7.5, sum.Cost);
    }

    [Theory]
    [InlineData(1.0, 2.0, -1)] // menor
    [InlineData(2.0, 1.0,  1)] // mayor
    [InlineData(3.0, 3.0,  0)] // igual
    public void CompareTo_ComparesByCost(double a, double b, int expectedSign)
    {
        var result = new Weight(a).CompareTo(new Weight(b));
        Assert.Equal(expectedSign, Math.Sign(result));
    }
}