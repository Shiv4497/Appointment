using System;
using System.ComponentModel.DataAnnotations;

namespace MultiHospitalAppointmentSystem.ViewModels
{
    public class RegisterViewModel
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }
        public int HospitalID { get; set; }

        // Additional for Patient Profile
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string ContactNumber { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Address { get; set; }
    }
}
