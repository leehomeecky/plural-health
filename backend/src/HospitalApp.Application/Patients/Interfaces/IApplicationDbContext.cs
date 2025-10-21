using HospitalApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Threading;
using System.Threading.Tasks;

namespace HospitalApp.Application.Interfaces;

public interface IApplicationDbContext
{
    DbSet<Patient> Patients { get; }
    DbSet<Identity> Identities { get; }
    DbSet<InsurancePolicy> InsurancePolicies { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
