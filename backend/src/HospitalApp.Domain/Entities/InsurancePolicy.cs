namespace HospitalApp.Domain.Entities;

public class InsurancePolicy
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid PatientId { get; set; }
    public string Insurer { get; set; } = default!;
    public string Plan { get; set; } = default!;
    public string MemberId { get; set; } = default!;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }

    public bool IsActive => DateTime.UtcNow >= StartDate && DateTime.UtcNow <= EndDate;
}
