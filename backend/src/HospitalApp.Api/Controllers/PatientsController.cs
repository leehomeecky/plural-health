using HospitalApp.Application.Patients.Commands.CreatePatient;
using HospitalApp.Application.Patients.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace HospitalApp.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PatientsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public PatientsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // POST api/patients
        [HttpPost]
        public async Task<IActionResult> CreatePatient([FromBody] CreatePatientCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        // GET api/patients
        [HttpGet]
        public async Task<IActionResult> GetPatients()
        {
            var result = await _mediator.Send(new GetPatientsQuery());
            return Ok(result);
        }
    }
}
