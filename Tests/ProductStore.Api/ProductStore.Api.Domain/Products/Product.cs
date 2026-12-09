using Intent.RoslynWeaver.Attributes;

[assembly: IntentTemplate("Intent.Entities.DomainEntity", Version = "2.0")]

namespace ProductStore.Api.Domain.Products
{
    /// <summary>
    /// A product in the store's catalogue.
    /// </summary>
    public class Product
    {
        public Product()
        {
            Name = null!;
            Sku = null!;
        }

        public Guid Id { get; set; }

        public string Name { get; set; }

        public string? Description { get; set; }

        public string Sku { get; set; }

        public decimal Price { get; set; }

        public int StockQuantity { get; set; }
    }
}