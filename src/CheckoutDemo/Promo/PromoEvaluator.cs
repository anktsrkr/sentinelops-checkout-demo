namespace CheckoutDemo.Promo;

public sealed record CouponMeta(int DiscountPct);

public sealed record Coupon(string Code, CouponMeta? Meta);

public sealed class PromoEvaluator
{
    public int Apply(int amountCents, Coupon? coupon)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(amountCents);

        if (coupon?.Meta is null)
        {
            return amountCents;
        }

        var discountPct = Math.Clamp(coupon.Meta.DiscountPct, 0, 100);
        var discountCents = (int)Math.Round(
            amountCents * (discountPct / 100m),
            0,
            MidpointRounding.AwayFromZero);

        return amountCents - discountCents;
    }
}
