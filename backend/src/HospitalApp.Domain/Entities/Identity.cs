using HospitalApp.Domain.Enums;

namespace HospitalApp.Domain.Entities;

public class Identity
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid PatientId { get; set; }
    public required IdentityType Type { get; set; }  // e.g., "Hospital ID", "National ID"
    public string Number { get; set; } = default!;

    // Simple validation property
    public bool IsValid => Type != IdentityType.Other && !string.IsNullOrWhiteSpace(Number);
}
