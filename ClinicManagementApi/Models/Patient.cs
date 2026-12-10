using System.ComponentModel.DataAnnotations;

namespace ClinicManagementApi.Models
{
    public class Patient
    {
        #region Primary Key & Basic Info
        public int Id { get; set; }

        [Required, MaxLength(120)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        public DateOnly DateOfBirth { get; set; }

        [Phone, MaxLength(30)]
        public string? Phone { get; set; }

        [MaxLength(200)]
        public string? Address { get; set; }
        #endregion

        #region Navigation Properties
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
        #endregion
    }
}
