using CheckoutDemo.Promo;
using Xunit;

namespace CheckoutDemo.Tests;

public sealed class PromoEvaluatorTests
{
    private readonly PromoEvaluator _sut = new();

    [Fact]
    public void Apply_ValidCoupon_AppliesPercentageDiscount()
    {
        var coupon = new Coupon("SAVE10", new CouponMeta(10));

        var total = _sut.Apply(2000, coupon);

        Assert.Equal(1800, total);
    }

    [Fact]
    public void Apply_NullCoupon_ReturnsOriginalAmount()
    {
        var total = _sut.Apply(2000, coupon: null);

        Assert.Equal(2000, total);
    }

    [Fact]
    public void Apply_LegacyNullMetadata_ReturnsOriginalAmount()
    {
        var coupon = new Coupon("LEGACY_NULL_META", Meta: null);

        var total = _sut.Apply(2000, coupon);

        Assert.Equal(2000, total);
    }

    [Fact]
    public void Apply_NegativeAmount_ThrowsArgumentOutOfRange()
    {
        var coupon = new Coupon("SAVE10", new CouponMeta(10));

        Assert.Throws<ArgumentOutOfRangeException>(() => _sut.Apply(-100, coupon));
    }

    [Fact]
    public void ApplyV2_ValidCoupon_AppliesPercentageDiscount()
    {
        var coupon = new Coupon("SAVE10", new CouponMeta(10));

        var total = _sut.ApplyV2(2000, coupon);

        Assert.Equal(1800, total);
    }

    [Fact]
    public void ApplyV2_LegacyNullMetadata_ReturnsOriginalAmount()
    {
        var coupon = new Coupon("LEGACY_NULL_META", Meta: null);

        var total = _sut.ApplyV2(2000, coupon);

        Assert.Equal(2000, total);
    }
}
