# SentinelOps Checkout Demo

Minimal .NET 10 source mirror used by SentinelOps Phase 3 (regression diff & root-cause analysis) and Phase 4 (automated PR remediation).

## Releases

- **`v2.3.7` (known-good baseline)**
  - `TaxCalculator.CalculateTaxCents` returns `0` for `taxExempt: true` orders and safely rounds tax for standard orders.
  - `PromoEvaluator.Apply` guards against `null` coupons and `null` coupon metadata (`LEGACY_NULL_META`).
  - All unit tests pass.

- **`v2.3.8` (intentional regressions)**
  - **Tax rounding v2 bug (`TaxCalculator`)**: When `taxExempt` is `true`, computes `amountCents / divisor` with `divisor = 0`, throwing `DivideByZeroException`. Non-tax-exempt orders remain unaffected.
  - **Promo v2 bug (`PromoEvaluator`)**: Introduces `ApplyV2` (and `enable_promo_v2` flag path in `Apply`) that dereferences `coupon.Meta!.DiscountPct` without a null guard, throwing `NullReferenceException` for legacy codes like `LEGACY_NULL_META`. Valid coupons like `SAVE10` remain unaffected.

## How SentinelOps Uses This Repo

1. Compares commit diff between `v2.3.7` and `v2.3.8` to localize regressions.
2. Runs targeted builds and tests (`dotnet build -c Release`, `dotnet test -c Release --no-build`).
3. Opens remediation PRs restoring null-metadata and tax-exempt guards so failing regression tests turn green.
