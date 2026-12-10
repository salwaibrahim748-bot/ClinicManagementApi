using ClinicManagementApi.Data;
using ClinicManagementApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagementApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AppointmentsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AppointmentsController(AppDbContext context)
        {
            _context = context;
        }

        #region Read Endpoints

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var appointments = await _context.Appointments.ToListAsync();
            return Ok(appointments);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var appointment = await _context.Appointments.FindAsync(id);
            if (appointment == null)
                return NotFound(new { message = $"Appointment with id {id} was not found." });

            return Ok(appointment);
        }

        #endregion

        #region Create, Update, Delete Endpoints

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Appointment appointment)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            bool doctorExists = await _context.Doctors.AnyAsync(d => d.Id == appointment.DoctorId);
            if (!doctorExists)
                return BadRequest(new { message = $"Doctor with id {appointment.DoctorId} does not exist." });

            bool patientExists = await _context.Patients.AnyAsync(p => p.Id == appointment.PatientId);
            if (!patientExists)
                return BadRequest(new { message = $"Patient with id {appointment.PatientId} does not exist." });

            bool isDoubleBooked = await _context.Appointments.AnyAsync(a =>
                a.DoctorId == appointment.DoctorId &&
                a.AppointmentDate == appointment.AppointmentDate);

            if (isDoubleBooked)
                return Conflict(new { message = "This doctor already has an appointment at the selected time." });

            _context.Appointments.Add(appointment);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = appointment.Id }, appointment);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] Appointment updatedAppointment)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var existing = await _context.Appointments.FindAsync(id);
            if (existing == null)
                return NotFound(new { message = $"Appointment with id {id} was not found." });

            bool doctorExists = await _context.Doctors.AnyAsync(d => d.Id == updatedAppointment.DoctorId);
            if (!doctorExists)
                return BadRequest(new { message = $"Doctor with id {updatedAppointment.DoctorId} does not exist." });

            bool patientExists = await _context.Patients.AnyAsync(p => p.Id == updatedAppointment.PatientId);
            if (!patientExists)
                return BadRequest(new { message = $"Patient with id {updatedAppointment.PatientId} does not exist." });

            bool isDoubleBooked = await _context.Appointments.AnyAsync(a =>
                a.Id != id &&
                a.DoctorId == updatedAppointment.DoctorId &&
                a.AppointmentDate == updatedAppointment.AppointmentDate);

            if (isDoubleBooked)
                return Conflict(new { message = "This doctor already has an appointment at the selected time." });

            existing.DoctorId = updatedAppointment.DoctorId;
            existing.PatientId = updatedAppointment.PatientId;
            existing.AppointmentDate = updatedAppointment.AppointmentDate;
            existing.Notes = updatedAppointment.Notes;

            await _context.SaveChangesAsync();
            return Ok(existing);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var appointment = await _context.Appointments.FindAsync(id);
            if (appointment == null)
                return NotFound(new { message = $"Appointment with id {id} was not found." });

            _context.Appointments.Remove(appointment);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        #endregion
    }
}