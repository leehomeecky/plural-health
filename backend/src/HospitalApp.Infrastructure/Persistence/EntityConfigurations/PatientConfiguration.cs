using HospitalApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HospitalApp.Infrastructure.Persistence.EntityConfigurations;

public class PatientConfiguration : IEntityTypeConfiguration<Patient>
{
    public void Configure(EntityTypeBuilder<Patient> builder)
    {
        builder.ToTable("Patients");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.FirstName).IsRequired().HasMaxLength(100);
        builder.Property(x => x.LastName).IsRequired().HasMaxLength(100);
        builder.Property(x => x.MiddleName).HasMaxLength(100);

        builder.Property(x => x.PrimaryPhone).IsRequired().HasMaxLength(20);
        builder.Property(x => x.Email).HasMaxLength(100);
        builder.Property(x => x.ContactAddress).HasMaxLength(250);

        builder.Property(x => x.PhotoUrl).HasMaxLength(255);

        builder.Property(x => x.Gender)
            .HasConversion<int>() // store enum as int
            .IsRequired();

        builder.Property(x => x.CreatedBy).IsRequired().HasMaxLength(100);

        builder.HasMany(x => x.Identities)
               .WithOne()
               .HasForeignKey(x => x.PatientId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(x => x.InsurancePolicies)
               .WithOne()
               .HasForeignKey(x => x.PatientId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
