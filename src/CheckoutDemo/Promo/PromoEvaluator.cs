namespace CheckoutDemo.Promo;

public sealed record CouponMeta(int DiscountPct);

public sealed record Coupon(string Code, CouponMeta? Meta);

public static class PromoEvaluator
{
    public static int Evaluate(int amountCents, Coupon? coupon)
    {
        if (coupon is null)
        {
            return amountCents;
        }

        if (coupon.Meta is null)
        {
            return amountCents;
        }

        return ApplyDiscount(amountCents, coupon.Meta.DiscountPct);
    }

    private static int ApplyDiscount(int amountCents, int discountPct) =>
        amountCents - (amountCents * discountPct / 100);
}