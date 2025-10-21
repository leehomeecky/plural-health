using HospitalApp.Application.Interfaces;
using HospitalApp.Domain.Entities;
using MediatR;

namespace HospitalApp.Application.Patients.Commands.CreatePatient;

public class CreatePatientCommandHandler : IRequestHandler<CreatePatientCommand, Guid>
{
    private readonly IApplicationDbContext _context;

    public CreatePatientCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Guid> Handle(CreatePatientCommand request, CancellationToken cancellationToken)
    {
        // Pre-check for duplicates
        bool exists = _context.Patients.Any(p =>
            p.PrimaryPhone == request.PrimaryPhone &&
            p.DateOfBirth == request.DateOfBirth &&
            p.Gender == request.Gender &&
            p.FirstName == request.FirstName &&
            p.LastName == request.LastName);

        if (exists)
            throw new Exception("Patient already exists with the same phone, DOB, and gender.");

        var patient = new Patient
        {
            Title = request.Title,
            FirstName = request.FirstName,
            LastName = request.LastName,
            MiddleName = request.MiddleName,
            Gender = request.Gender,
            DateOfBirth = request.DateOfBirth,
            PrimaryPhone = request.PrimaryPhone,
            Email = request.Email,
            StateOfOrigin = request.StateOfOrigin,
            Nationality = request.Nationality,
            ContactAddress = request.ContactAddress,
            PhotoUrl = request.PhotoUrl,
            FacilityId = request.FacilityId,
            CreatedBy = request.CreatedBy,
            CreatedAt = DateTime.UtcNow
        };

        // Identity
        var identity = new Identity
        {
            PatientId = patient.Id,
            Type = request.IdentityType,
            Number = request.IdentityNumber
        };

        patient.Identities.Add(identity);

        _context.Patients.Add(patient);
        await _context.SaveChangesAsync(cancellationToken);

        return patient.Id;
    }
}
