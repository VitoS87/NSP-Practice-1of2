using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FurnitureSales.Api.Models;

[Table("Sales")]
public class Sale
{
    [Key]
    public long SaleId { get; set; }

    public long ContractId { get; set; }
    public Contract? Contract { get; set; }

    public long ModelId { get; set; }
    public FurnitureModel? Model { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Количество должно быть > 0")]
    public int Quantity { get; set; }
}