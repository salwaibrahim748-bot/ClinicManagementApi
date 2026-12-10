using System.ComponentModel.DataAnnotations;

namespace ClinicManagementApi.Models
{
    public class Doctor
    {
        #region Primary Key & Basic Info
        public int Id { get; set; }

        [Required, MaxLength(120)]
        public string FullName { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string Specialization { get; set; } = string.Empty;

        [Required, EmailAddress, MaxLength(150)]
        public string Email { get; set; } = string.Empty;

        [Phone, MaxLength(30)]
        public string? Phone { get; set; }
        #endregion

        #region Navigation Properties
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
        #endregion
    }
}