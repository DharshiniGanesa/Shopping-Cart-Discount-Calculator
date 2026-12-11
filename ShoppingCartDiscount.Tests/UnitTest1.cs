using Xunit;
using ShoppingCartDiscount;

namespace ShoppingCartDiscount.Tests
{
    public class DiscountCalculatorTests
    {
        private readonly DiscountCalculator _calculator = new DiscountCalculator();

        [Fact]
        public void CalculateFinalPrice_WithTenPercentDiscount_ReturnsNineHundred()
        {
            var result = _calculator.CalculateFinalPrice(1000m, 10m);
            Assert.Equal(900m, result);
        }

        [Fact]
        public void CalculateFinalPrice_WithZeroDiscount_ReturnsOriginalPrice()
        {
            var result = _calculator.CalculateFinalPrice(1000m, 0m);
            Assert.Equal(1000m, result);
        }

        [Fact]
        public void CalculateFinalPrice_WithDiscountAbove100_ThrowsException()
        {
            Assert.Throws<ArgumentException>(() =>
                _calculator.CalculateFinalPrice(1000m, 120m));
        }

        [Fact]
        public void CalculateFinalPrice_WithNegativePrice_ThrowsException()
        {
            Assert.Throws<ArgumentException>(() =>
                _calculator.CalculateFinalPrice(-100m, 10m));
        }

        [Fact]
        public void CalculateFinalPrice_WithNegativeDiscount_ThrowsException()
        {
            Assert.Throws<ArgumentException>(() =>
                _calculator.CalculateFinalPrice(1000m, -10m));
        }
    }
}