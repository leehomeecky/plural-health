using HospitalApp.Domain.Enums;
using MediatR;
using System;

namespace HospitalApp.Application.Patients.Commands.CreatePatient;

public class CreatePatientCommand : IRequest<Guid>
{
    public string Title { get; set; } = default!;
    public string FirstName { get; set; } = default!;
    public string LastName { get; set; } = default!;
    public string? MiddleName { get; set; }

    public Gender Gender { get; set; }
    public DateTime DateOfBirth { get; set; }

    public string PrimaryPhone { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string StateOfOrigin { get; set; } = default!;
    public string Nationality { get; set; } = default!;
    public string ContactAddress { get; set; } = default!;

    public string? PhotoUrl { get; set; }

    // Identity
    public IdentityType IdentityType { get; set; }
    public string IdentityNumber { get; set; } = default!;

    // Audit
    public Guid FacilityId { get; set; }
    public string CreatedBy { get; set; } = default!;
}
