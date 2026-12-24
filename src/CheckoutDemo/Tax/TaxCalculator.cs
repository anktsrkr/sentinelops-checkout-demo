namespace CheckoutDemo.Tax;

public sealed class TaxCalculator
{
    public int CalculateTaxCents(int amountCents, decimal taxRate, bool taxExempt)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(amountCents);
        ArgumentOutOfRangeException.ThrowIfNegative(taxRate);

        if (taxExempt)
        {
            return 0;
        }

        return (int)Math.Round(amountCents * taxRate, 0, MidpointRounding.AwayFromZero);
    }
}
