using FurnitureSales.Api.Models;

namespace FurnitureSales.Api.Data;

public static class DbSeeder
{
    public static void Seed(AppDbContext db)
    {
        if (db.Models.Any()) return;

        db.Models.AddRange(
            new FurnitureModel { Name = "Диван угловой", Article = "DIV-01", Characteristics = "Велюр, 240x170", Price = 54900 },
            new FurnitureModel { Name = "Кресло мягкое", Article = "CHR-02", Characteristics = "Кожа, 90x85", Price = 21900 },
            new FurnitureModel { Name = "Стол обеденный", Article = "TBL-03", Characteristics = "Массив дуба, 160x90", Price = 38500 },
            new FurnitureModel { Name = "Шкаф-купе", Article = "WRD-04", Characteristics = "ЛДСП, 220x240", Price = 47200 },
            new FurnitureModel { Name = "Кровать двусп.", Article = "BED-05", Characteristics = "Массив ясеня, 180x200", Price = 52300 }
        );

        db.Customers.AddRange(
            new Customer { Code = "C-001", Name = "ООО «МебельГрупп»", Address = "г. Москва, ул. Ленина, 1", Phone = "+7 495 111-22-33" },
            new Customer { Code = "C-002", Name = "ИП Иванов И.И.", Address = "г. Тула, пр. Ленина, 10", Phone = "+7 900 222-33-44" },
            new Customer { Code = "C-003", Name = "ООО «УютСервис»", Address = "г. Казань, ул. Баумана, 5", Phone = "+7 843 333-44-55" },
            new Customer { Code = "C-004", Name = "ООО «СтройДом»", Address = "г. Самара, ул. Мира, 12", Phone = "+7 846 444-55-66" },
            new Customer { Code = "C-005", Name = "ИП Петрова А.С.", Address = "г. Рязань, ул. Свободы, 3", Phone = "+7 491 555-66-77" }
        );

        db.SaveChanges();

        db.Contracts.AddRange(
            new Contract { Number = "Д-2024-001", CustomerId = 1, SignedDate = new(2024, 1, 15), ExecutionDate = new(2024, 2, 15), Status = "Исполнен" },
            new Contract { Number = "Д-2024-002", CustomerId = 1, SignedDate = new(2024, 3, 10), ExecutionDate = new(2024, 4, 10), Status = "Исполнен" },
            new Contract { Number = "Д-2024-003", CustomerId = 2, SignedDate = new(2024, 5, 2), ExecutionDate = new(2024, 6, 1), Status = "Исполнен" },
            new Contract { Number = "Д-2024-004", CustomerId = 3, SignedDate = new(2024, 6, 18), ExecutionDate = new(2024, 7, 18), Status = "Исполнен" },
            new Contract { Number = "Д-2024-005", CustomerId = 3, SignedDate = new(2024, 8, 1), ExecutionDate = new(2024, 9, 1), Status = "В работе" },
            new Contract { Number = "Д-2024-006", CustomerId = 4, SignedDate = new(2024, 9, 12), ExecutionDate = new(2024, 10, 12), Status = "В работе" },
            new Contract { Number = "Д-2024-007", CustomerId = 5, SignedDate = new(2024, 10, 5), ExecutionDate = new(2024, 11, 5), Status = "В работе" },
            new Contract { Number = "Д-2024-008", CustomerId = 5, SignedDate = new(2024, 11, 20), ExecutionDate = new(2024, 12, 20), Status = "В работе" }
        );

        db.SaveChanges();

        db.Sales.AddRange(
            new Sale { ContractId = 1, ModelId = 1, Quantity = 2 },
            new Sale { ContractId = 1, ModelId = 3, Quantity = 1 },
            new Sale { ContractId = 1, ModelId = 4, Quantity = 1 },
            new Sale { ContractId = 2, ModelId = 2, Quantity = 4 },
            new Sale { ContractId = 2, ModelId = 5, Quantity = 1 },
            new Sale { ContractId = 3, ModelId = 1, Quantity = 1 },
            new Sale { ContractId = 3, ModelId = 2, Quantity = 2 },
            new Sale { ContractId = 4, ModelId = 3, Quantity = 3 },
            new Sale { ContractId = 4, ModelId = 4, Quantity = 2 },
            new Sale { ContractId = 4, ModelId = 5, Quantity = 1 },
            new Sale { ContractId = 5, ModelId = 1, Quantity = 1 },
            new Sale { ContractId = 5, ModelId = 5, Quantity = 2 },
            new Sale { ContractId = 6, ModelId = 2, Quantity = 3 },
            new Sale { ContractId = 7, ModelId = 3, Quantity = 2 },
            new Sale { ContractId = 8, ModelId = 4, Quantity = 1 }
        );

        db.SaveChanges();
    }
}