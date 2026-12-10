using ClinicManagementApi.Data;
using ClinicManagementApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagementApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DoctorsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public DoctorsController(AppDbContext context)
        {
            _context = context;
        }

        #region Read Endpoints

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var doctors = await _context.Doctors.ToListAsync();
            return Ok(doctors);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var doctor = await _context.Doctors.FindAsync(id);
            if (doctor == null)
                return NotFound(new { message = $"Doctor with id {id} was not found." });

            return Ok(doctor);
        }

        #endregion

        #region Create, Update, Delete Endpoints

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Doctor doctor)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _context.Doctors.Add(doctor);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = doctor.Id }, doctor);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] Doctor updatedDoctor)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var existingDoctor = await _context.Doctors.FindAsync(id);
            if (existingDoctor == null)
                return NotFound(new { message = $"Doctor with id {id} was not found." });

            existingDoctor.FullName = updatedDoctor.FullName;
            existingDoctor.Specialization = updatedDoctor.Specialization;
            existingDoctor.Email = updatedDoctor.Email;
            existingDoctor.Phone = updatedDoctor.Phone;

            await _context.SaveChangesAsync();
            return Ok(existingDoctor);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var doctor = await _context.Doctors.FindAsync(id);
            if (doctor == null)
                return NotFound(new { message = $"Doctor with id {id} was not found." });

            bool hasAppointments = await _context.Appointments.AnyAsync(a => a.DoctorId == id);
            if (hasAppointments)
                return BadRequest(new { message = "Cannot delete a doctor who has existing appointments." });

            _context.Doctors.Remove(doctor);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        #endregion
    }
}