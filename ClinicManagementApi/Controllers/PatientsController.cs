using ClinicManagementApi.Data;
using ClinicManagementApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagementApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PatientsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PatientsController(AppDbContext context)
        {
            _context = context;
        }

        #region Read Endpoints

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var patients = await _context.Patients.ToListAsync();
            return Ok(patients);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var patient = await _context.Patients.FindAsync(id);
            if (patient == null)
                return NotFound(new { message = $"Patient with id {id} was not found." });

            return Ok(patient);
        }

        #endregion

        #region Create, Update, Delete Endpoints

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Patient patient)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _context.Patients.Add(patient);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = patient.Id }, patient);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] Patient updatedPatient)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var existingPatient = await _context.Patients.FindAsync(id);
            if (existingPatient == null)
                return NotFound(new { message = $"Patient with id {id} was not found." });

            existingPatient.FullName = updatedPatient.FullName;
            existingPatient.Phone = updatedPatient.Phone;
            existingPatient.DateOfBirth = updatedPatient.DateOfBirth;

            await _context.SaveChangesAsync();
            return Ok(existingPatient);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var patient = await _context.Patients.FindAsync(id);
            if (patient == null)
                return NotFound(new { message = $"Patient with id {id} was not found." });

            bool hasAppointments = await _context.Appointments.AnyAsync(a => a.PatientId == id);
            if (hasAppointments)
                return BadRequest(new { message = "Cannot delete a patient who has existing appointments." });

            _context.Patients.Remove(patient);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        #endregion
    }
}