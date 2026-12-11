namespace ShoppingCartDiscount
{
    public class DiscountCalculator
    {
        public decimal CalculateFinalPrice(decimal originalPrice, decimal discountPercentage)
        {
            if (originalPrice < 0)
            {
                throw new ArgumentException("Original price cannot be negative.");
            }

            if (discountPercentage < 0 || discountPercentage > 100)
            {
                throw new ArgumentException("Discount must be between 0 and 100.");
            }

            return originalPrice - (originalPrice * discountPercentage / 100);
        }
    }
}