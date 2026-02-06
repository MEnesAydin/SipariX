using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Repositories.EFCore.Config;

public class RoleConfiguration : IEntityTypeConfiguration<IdentityRole>
{
    public void Configure(EntityTypeBuilder<IdentityRole> builder)
    {
        builder.HasData(
            new IdentityRole
            {
                Name = "Waiter",
                NormalizedName = "WAITER"
            },
            new IdentityRole()
            {
                Name = "ChiefWaiter",
                NormalizedName = "CHIEFWAITER"
            },
            new IdentityRole
            {
                Name = "Cashier",
                NormalizedName = "CASHIER"
            },
            new IdentityRole
            {
                Name = "Admin",
                NormalizedName = "ADMIN"
            }
        );
    }
}