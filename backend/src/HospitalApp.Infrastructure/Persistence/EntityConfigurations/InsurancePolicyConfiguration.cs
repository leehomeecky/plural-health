using HospitalApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HospitalApp.Infrastructure.Persistence.EntityConfigurations;

public class InsurancePolicyConfiguration : IEntityTypeConfiguration<InsurancePolicy>
{
    public void Configure(EntityTypeBuilder<InsurancePolicy> builder)
    {
        builder.ToTable("InsurancePolicies");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Insurer).IsRequired().HasMaxLength(100);
        builder.Property(x => x.Plan).IsRequired().HasMaxLength(100);
        builder.Property(x => x.MemberId).IsRequired().HasMaxLength(100);

        builder.Property(x => x.StartDate).IsRequired();
        builder.Property(x => x.EndDate).IsRequired();
    }
}
