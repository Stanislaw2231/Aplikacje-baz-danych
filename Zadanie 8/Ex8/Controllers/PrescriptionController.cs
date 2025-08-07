using Ex8.Contracts;
using Ex8.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace Ex8.Controllers
{
    [ApiController]
    [Route("api/prescriptions")]
    public class PrescriptionsController(IPrescriptionService prescriptionService) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> CreatePrescription(NewPrescriptionDto request)
        {
            try
            {
                await prescriptionService.CreatePrescription(request);
                return Ok("Created prescription");
            }
            catch (ArgumentException e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpGet("{idPatient}")]
        public async Task<IActionResult> GetPatient(int idPatient)
        {
            var data = await prescriptionService.GetPatient(idPatient);
            return data == null ? NotFound() : Ok(data);
        }
    }
}