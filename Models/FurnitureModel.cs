using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FurnitureSales.Api.Models;

[Table("Models")]
public class FurnitureModel
{
    [Key]
    public long ModelId { get; set; }

    [Required, MaxLength(200)]
    public string Name { get; set; } = "";

    [Required, MaxLength(50)]
    public string Article { get; set; } = "";

    public string Characteristics { get; set; } = "";

    [Range(0.01, double.MaxValue, ErrorMessage = "Стоимость должна быть > 0")]
    public decimal Price { get; set; }
}