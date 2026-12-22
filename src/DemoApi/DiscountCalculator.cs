namespace DemoApi;

public static class DiscountCalculator
{
    public static decimal Apply(decimal price, decimal percent)
    {
        if (price < 0)
            throw new ArgumentOutOfRangeException(nameof(price));
        if (percent < 0 || percent > 100)
            throw new ArgumentOutOfRangeException(nameof(percent));

        return price - (price * percent / 100);
    }
}