namespace FoodY.Services
{
    /// <summary>
    /// Single source of truth for the delivery fee rules so the checkout page,
    /// the payment action and the confirmation page all agree.
    /// </summary>
    public static class Pricing
    {
        public const decimal DeliveryFee = 60m;
        public const decimal FreeDeliveryAbove = 999m;

        public static decimal DeliveryFor(decimal subtotal)
            => subtotal <= 0m || subtotal >= FreeDeliveryAbove ? 0m : DeliveryFee;

        public static decimal TotalFor(decimal subtotal) => subtotal + DeliveryFor(subtotal);

        /// <summary>Khalti expects amounts in paisa (1 rupee = 100 paisa).</summary>
        public static int ToPaisa(decimal amount)
            => (int)Math.Round(amount * 100m, MidpointRounding.AwayFromZero);
    }
}
