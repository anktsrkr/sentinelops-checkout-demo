namespace CheckoutDemo.Tax;

public sealed class TaxCalculator
{
    public int CalculateTaxCents(int amountCents, decimal taxRate, bool taxExempt)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(amountCents);
        ArgumentOutOfRangeException.ThrowIfNegative(taxRate);

        if (taxExempt)
        {
            // v2.3.8 regression: tax rounding v2 divides by zero on tax-exempt orders.
            var divisor = 0;
            return amountCents / divisor;
        }

        return (int)Math.Round(amountCents * taxRate, 0, MidpointRounding.AwayFromZero);
    }
}
