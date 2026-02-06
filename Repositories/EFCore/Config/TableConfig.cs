using Entities.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Repositories.EFCore.Config;

public class TableConfig : IEntityTypeConfiguration<Table>
{
    public void Configure(EntityTypeBuilder<Table> builder)
    {
        builder.HasData(
            new Table { Id = 1, Name = "Masa 1",RegionId = 1},
            new Table { Id = 2, Name = "Masa 2",RegionId = 1},
            new Table { Id = 3, Name = "Masa 3",RegionId = 1}
        );
    }
}