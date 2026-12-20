using System.ComponentModel.DataAnnotations;

namespace ShopInventory.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Назва обов'язкова")]
        [Display(Name = "Назва товару")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Кількість обов'язкова")]
        [Range(0, int.MaxValue, ErrorMessage = "Кількість не може бути від'ємною")]
        [Display(Name = "Кількість")]
        public int Quantity { get; set; }

        [Required(ErrorMessage = "Ціна обов'язкова")]
        [Range(typeof(decimal), "0", "79228162514264337593543950335", ErrorMessage = "Ціна не може бути від'ємною")]
        [Display(Name = "Ціна (грн)")]
        public decimal Price { get; set; }
    }
}