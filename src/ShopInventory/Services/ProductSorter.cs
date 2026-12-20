using ShopInventory.Models;

namespace ShopInventory.Services
{
    public static class ProductSorter
    {
        public static List<Product> SortByQuantity(IEnumerable<Product> products)
        {
            return products.OrderBy(p => p.Quantity).ToList();
        }
    }
}