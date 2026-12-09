using Intent.RoslynWeaver.Attributes;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.Application.Dtos.DtoModel", Version = "1.0")]

namespace ProductStore.Api.Application.Products
{
    public record ProductDto
    {
        public ProductDto()
        {
            Name = null!;
            Sku = null!;
        }

        public Guid Id { get; init; }
        public string Name { get; init; }
        public string? Description { get; init; }
        public string Sku { get; init; }
        public decimal Price { get; init; }
        public int StockQuantity { get; init; }
    }
}