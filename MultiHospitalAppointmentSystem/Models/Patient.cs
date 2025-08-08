using System.ComponentModel.DataAnnotations;

namespace MultiHospitalAppointmentSystem.Models
{
    public class Patient
    {
        public int PatientID { get; set; }

        [Required]
        public string FirstName { get; set; }

        [Required]
        public string LastName { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Gender { get; set; }

        [Required]
        public DateTime DateOfBirth { get; set; }

        [Required]
        public string Password { get; set; }

        // ✅ New Fields
        [Required]
        public string ContactNumber { get; set; }

        [Required]
        public string Address { get; set; }
    }
}
