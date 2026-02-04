using Domain.Entities.Auth;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations.Auth;

public class UserExternalLoginConfiguration : IEntityTypeConfiguration<UserExternalLogin>
{
    public void Configure(EntityTypeBuilder<UserExternalLogin> builder)
    {
        builder.ToTable("UserExternalLogins");

        builder.HasKey(uel => uel.Id);

        builder.Property(uel => uel.Provider)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(uel => uel.ProviderKey)
            .HasMaxLength(256)
            .IsRequired();

        builder.HasIndex(uel => new { uel.Provider, uel.ProviderKey })
            .IsUnique();
    }
}
