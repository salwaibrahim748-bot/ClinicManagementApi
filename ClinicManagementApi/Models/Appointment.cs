using System.ComponentModel.DataAnnotations;

namespace ClinicManagementApi.Models
{
    public class Appointment
    {
        #region Primary Key & Foreign Keys
        public int Id { get; set; }

        [Required]
        public int DoctorId { get; set; }

        [Required]
        public int PatientId { get; set; }
        #endregion

        #region Appointment Details
        [Required]
        public DateTime AppointmentDate { get; set; }

        [Required, MaxLength(30)]
        public string Status { get; set; } = "Scheduled";

        [MaxLength(500)]
        public string? Notes { get; set; }
        #endregion

        #region Navigation Properties
        public Doctor? Doctor { get; set; }
        public Patient? Patient { get; set; }
        #endregion
    }
}