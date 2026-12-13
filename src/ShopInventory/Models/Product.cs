using System.ComponentModel.DataAnnotations;

namespace ShopInventory.Models;

public class Product
{
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;

    [Range(0, int.MaxValue)]
    public int Quantity { get; set; }

    [Range(typeof(decimal), "0.0000000000000000000000000001", "79228162514264337593543950335")]
    public decimal Price { get; set; }
}
