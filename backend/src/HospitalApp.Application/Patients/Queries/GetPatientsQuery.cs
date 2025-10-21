using HospitalApp.Application.Interfaces;
using HospitalApp.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HospitalApp.Application.Patients.Queries
{
    public record GetPatientsQuery() : IRequest<List<Patient>>;

    public class GetPatientsQueryHandler : IRequestHandler<GetPatientsQuery, List<Patient>>
    {
        private readonly IApplicationDbContext _context;

        public GetPatientsQueryHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Patient>> Handle(GetPatientsQuery request, CancellationToken cancellationToken)
        {
            return await _context.Patients.ToListAsync(cancellationToken);
        }
    }
}
