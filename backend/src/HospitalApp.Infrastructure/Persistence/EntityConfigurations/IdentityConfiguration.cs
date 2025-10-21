using HospitalApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HospitalApp.Infrastructure.Persistence.EntityConfigurations;

public class IdentityConfiguration : IEntityTypeConfiguration<Identity>
{
    public void Configure(EntityTypeBuilder<Identity> builder)
    {
        builder.ToTable("Identities");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Type)
            .HasConversion<int>() // enum → int
            .IsRequired();

        builder.Property(x => x.Number)
            .IsRequired()
            .HasMaxLength(50);
    }
}
