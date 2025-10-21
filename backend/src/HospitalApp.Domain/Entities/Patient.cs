using HospitalApp.Domain.Enums;

namespace HospitalApp.Domain.Entities;

public class Patient
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Title { get; set; } = default!;
    public string FirstName { get; set; } = default!;
    public string LastName { get; set; } = default!;
    public string? MiddleName { get; set; }

    public Gender Gender { get; set; } = default!;
    public DateTime DateOfBirth { get; set; }

    public string PrimaryPhone { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string StateOfOrigin { get; set; } = default!;
    public string Nationality { get; set; } = default!;
    public string ContactAddress { get; set; } = default!;

    public string? PhotoUrl { get; set; }

    public Guid FacilityId { get; set; }

    // Navigation properties
    public ICollection<Identity> Identities { get; set; } = new List<Identity>();
    public ICollection<InsurancePolicy> InsurancePolicies { get; set; } = new List<InsurancePolicy>();

    public bool HasInsurance => InsurancePolicies.Any(p => p.IsActive);

    // Audit
    public string CreatedBy { get; set; } = default!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
