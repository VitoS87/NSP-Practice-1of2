namespace FurnitureSales.Api.Dtos;

// ============== Модели мебели ==============
public record ModelDto(long ModelId, string Name, string Article, string Characteristics, decimal Price);
public record ModelCreateDto(string Name, string Article, string Characteristics, decimal Price);

// ============== Покупатели ==============
public record CustomerDto(long CustomerId, string Code, string Name, string Address, string Phone);
public record CustomerCreateDto(string Code, string Name, string Address, string Phone);

// ============== Договоры ==============
public record ContractDto(long ContractId, string Number, long CustomerId,
                          string CustomerName, DateTime SignedDate, DateTime ExecutionDate,
                          string Status, decimal Total);
public record ContractCreateDto(string Number, long CustomerId,
                                DateTime SignedDate, DateTime ExecutionDate, string Status);

// ============== Продажи ==============
public record SaleDto(long SaleId, long ContractId, string ContractNumber,
                      long ModelId, string ModelName, decimal UnitPrice,
                      int Quantity, decimal Sum);
public record SaleCreateDto(long ContractId, long ModelId, int Quantity);