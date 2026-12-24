namespace CheckoutDemo.Promo;

public sealed record CouponMeta(int DiscountPct);

public sealed record Coupon(string Code, CouponMeta? Meta);

public sealed class PromoEvaluator
{
    public int Apply(int amountCents, Coupon? coupon) =>
        Apply(amountCents, coupon, enablePromoV2: false);

    public int Apply(int amountCents, Coupon? coupon, bool enablePromoV2)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(amountCents);

        if (coupon is null)
        {
            return amountCents;
        }

        if (enablePromoV2)
        {
            return ApplyV2(amountCents, coupon);
        }

        if (coupon.Meta is null)
        {
            return amountCents;
        }

        return ApplyDiscount(amountCents, coupon.Meta.DiscountPct);
    }

    public int ApplyV2(int amountCents, Coupon coupon)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(amountCents);

        // v2.3.8 regression: dereferences coupon.Meta without null guard (throws on LEGACY_NULL_META).
        return ApplyDiscount(amountCents, coupon.Meta!.DiscountPct);
    }

    private static int ApplyDiscount(int amountCents, int rawDiscountPct)
    {
        var discountPct = Math.Clamp(rawDiscountPct, 0, 100);
        var discountCents = (int)Math.Round(
            amountCents * (discountPct / 100m),
            0,
            MidpointRounding.AwayFromZero);

        return amountCents - discountCents;
    }
}
