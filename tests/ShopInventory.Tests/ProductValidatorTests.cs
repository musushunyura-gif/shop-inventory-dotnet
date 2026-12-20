using ShopInventory.Models;
using ShopInventory.Services;
using Xunit;

namespace ShopInventory.Tests
{
    public class ProductValidatorTests
    {
        [Fact]
        public void IsValid_ValidProduct_ReturnsTrue()
        {
            var product = new Product { Name = "Хліб", Quantity = 5, Price = 10m };
            Assert.True(ProductValidator.IsValid(product));
        }

        [Fact]
        public void IsValid_ZeroQuantityAndPrice_ReturnsTrue()
        {
            var product = new Product { Name = "Хліб", Quantity = 0, Price = 0m };
            Assert.True(ProductValidator.IsValid(product));
        }

        [Fact]
        public void IsValid_NegativeQuantity_ReturnsFalse()
        {
            var product = new Product { Name = "Хліб", Quantity = -1, Price = 10m };
            Assert.False(ProductValidator.IsValid(product));
        }

        [Fact]
        public void IsValid_NegativePrice_ReturnsFalse()
        {
            var product = new Product { Name = "Хліб", Quantity = 5, Price = -0.01m };
            Assert.False(ProductValidator.IsValid(product));
        }
    }
}