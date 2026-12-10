using System.ComponentModel.DataAnnotations;

namespace ClinicManagementApi.DTOs
{
    #region Doctor DTOs
    public class CreateDoctorDto
    {
        [Required, MaxLength(120)]
        public string FullName { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string Specialization { get; set; } = string.Empty;

        [Required, EmailAddress, MaxLength(150)]
        public string Email { get; set; } = string.Empty;

        [Phone, MaxLength(30)]
        public string? Phone { get; set; }
    }

    public class UpdateDoctorDto : CreateDoctorDto
    {
    }

    public class DoctorResponseDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Specialization { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Phone { get; set; }
    }
    #endregion
}