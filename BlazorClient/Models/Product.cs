using System.ComponentModel.DataAnnotations;

namespace BlazorClient.Models;

public class Product
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Название обязательно")]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string Description { get; set; } = string.Empty;

    [Range(0.01, double.MaxValue, ErrorMessage = "Цена должна быть больше 0")]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Количество не может быть отрицательным")]
    public int Quantity { get; set; }

    [MaxLength(100)]
    public string Category { get; set; } = string.Empty;
}
