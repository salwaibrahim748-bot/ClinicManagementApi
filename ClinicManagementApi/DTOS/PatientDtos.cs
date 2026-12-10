using System.ComponentModel.DataAnnotations;

namespace ClinicManagementApi.DTOs
{
    #region Patient DTOs
    public class CreatePatientDto
    {
        [Required, MaxLength(120)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        public DateOnly DateOfBirth { get; set; }

        [Phone, MaxLength(30)]
        public string? Phone { get; set; }

        [MaxLength(200)]
        public string? Address { get; set; }
    }

    public class UpdatePatientDto : CreatePatientDto
    {
    }

    public class PatientResponseDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public DateOnly DateOfBirth { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
    }
    #endregion
}