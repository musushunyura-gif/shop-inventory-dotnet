using ShopInventory.Models;
using ShopInventory.Services;
using Xunit;

namespace ShopInventory.Tests
{
    public class ProductSorterTests
    {
        [Fact]
        public void SortByQuantity_LowerQuantityFirst()
        {
            var products = new[]
            {
                new Product { Name = "A", Quantity = 5, Price = 1m },
                new Product { Name = "B", Quantity = 1, Price = 1m },
                new Product { Name = "C", Quantity = 3, Price = 1m }
            };

            var sorted = ProductSorter.SortByQuantity(products);

            Assert.Equal(1, sorted[0].Quantity);
            Assert.Equal(3, sorted[1].Quantity);
            Assert.Equal(5, sorted[2].Quantity);
        }
    }
}