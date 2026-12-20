using ShopInventory.Models;

namespace ShopInventory.Services
{
    public static class ProductValidator
    {
        public static bool IsValid(Product product)
        {
            if (product == null) return false;
            return product.Quantity >= 0 && product.Price >= 0;
        }
    }
}