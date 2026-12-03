namespace Travel.Web.Helpers
{
    public static class PricingRules
    {
        public const decimal ChildRate = 0.5m;   // çocuk = yetişkin fiyatının %50'si

        public static decimal Total(decimal price, int adults, int children)
            => Math.Round(price * adults + price * ChildRate * children, 2);
    }
}
