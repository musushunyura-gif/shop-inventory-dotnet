using System.ComponentModel.DataAnnotations;

namespace ShopInventory.Models;

public class Product
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Назва обов'язкова")]
    [Display(Name = "Назва товару")]
    public string Name { get; set; } = string.Empty;

    [Range(0, int.MaxValue, ErrorMessage = "Кількість не може бути від'ємною")]
    [Display(Name = "Кількість")]
    public int Quantity { get; set; }

    [Range(typeof(decimal), "0.01", "9999999.99", ErrorMessage = "Ціна має бути більшою за 0")]
    [Display(Name = "Ціна (грн)")]
    public decimal Price { get; set; }
}