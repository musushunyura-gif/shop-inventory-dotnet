using System.ComponentModel;

namespace ShopInventory.Models
{
    public class InvoiceResult
    {
        [Description("List of product items extracted from the invoice text")]
        public List<InvoiceItem> Items { get; set; } = new();
    }

    public class InvoiceItem
    {
        [Description("Product name")]
        public string Name { get; set; } = string.Empty;

        [Description("Product quantity as a non-negative integer")]
        public int Quantity { get; set; }

        [Description("Product price per unit as a non-negative number")]
        public decimal Price { get; set; }
    }
}
