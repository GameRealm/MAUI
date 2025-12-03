using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
namespace Laboratory_7.Models;

public class Pizza
{
    public Guid PizzaId { get; set; } = Guid.NewGuid();

    [Required(ErrorMessage = "Назва обов'язкова")]
    public string? Name { get; set; }

    [Required(ErrorMessage = "Опис обов'язковий")]
    public string? Description { get; set; }

    [Range(1, 1000, ErrorMessage = "Ціна повинна бути між 1 і 1000")]
    public decimal Price { get; set; }
    public bool IsDeleted { get; set; } = false;

    [JsonIgnore]
    public ICollection<OrderItem>? OrderItems { get; set; }
}