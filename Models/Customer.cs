using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FurnitureSales.Api.Models;

[Table("Customers")]
public class Customer
{
    [Key]
    public long CustomerId { get; set; }

    [Required, MaxLength(20)]
    public string Code { get; set; } = "";

    [Required, MaxLength(200)]
    public string Name { get; set; } = "";

    public string Address { get; set; } = "";
    public string Phone { get; set; } = "";
}