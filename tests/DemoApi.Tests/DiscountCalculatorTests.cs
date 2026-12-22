using DemoApi;

namespace DemoApi.Tests;

public class DiscountCalculatorTests
{
    [Theory]
    [InlineData(200, 10, 180)]
    [InlineData(200, 0, 200)]
    [InlineData(200, 100, 0)]
    public void Apply_ValidInput_ReturnsDiscountedPrice(
        int price, int percent, int expected)
    {
        var result = DiscountCalculator.Apply(price, percent);

        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(-1, 10)]
    [InlineData(200, -5)]
    [InlineData(200, 150)]
    public void Apply_InvalidInput_Throws(int price, int percent)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => DiscountCalculator.Apply(price, percent));
    }
}