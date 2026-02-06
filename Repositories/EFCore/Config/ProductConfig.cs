using Entities.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Repositories.EFCore.Config;

public class ProductConfig : IEntityTypeConfiguration<Product> // Changed from Category to Product
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.HasData(
            new Product { Id = 1, CategoryId = 1, Name = "Mantı",Price = 100},
            new Product { Id = 2, CategoryId = 2, Name = "Çay", Price = 10}
        );
    }
}