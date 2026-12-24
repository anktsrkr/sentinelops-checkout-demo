using CheckoutDemo.Tax;
using Xunit;

namespace CheckoutDemo.Tests;

public sealed class TaxCalculatorTests
{
    private readonly TaxCalculator _sut = new();

    [Fact]
    public void CalculateTaxCents_StandardOrder_RoundsAwayFromZero()
    {
        var tax = _sut.CalculateTaxCents(1000, 0.0825m, taxExempt: false);

        Assert.Equal(83, tax);
    }

    [Fact]
    public void CalculateTaxCents_ZeroAmount_ReturnsZero()
    {
        var tax = _sut.CalculateTaxCents(0, 0.08m, taxExempt: false);

        Assert.Equal(0, tax);
    }

    [Fact]
    public void CalculateTaxCents_TaxExemptOrder_ReturnsZero()
    {
        var tax = _sut.CalculateTaxCents(2500, 0.08m, taxExempt: true);

        Assert.Equal(0, tax);
    }

    [Fact]
    public void CalculateTaxCents_NegativeAmount_ThrowsArgumentOutOfRange()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            _sut.CalculateTaxCents(-1, 0.08m, taxExempt: false));
    }
}
