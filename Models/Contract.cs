using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FurnitureSales.Api.Models;

[Table("Contracts")]
public class Contract
{
    [Key]
    public long ContractId { get; set; }

    [Required, MaxLength(50)]
    public string Number { get; set; } = "";

    public long CustomerId { get; set; }
    public Customer? Customer { get; set; }

    public DateTime SignedDate { get; set; }
    public DateTime ExecutionDate { get; set; }
    public string Status { get; set; } = "В работе";
}