using System.Numerics;

namespace MultiHospitalAppointmentSystem.Models
{
    public class Hospital
    {
        public int HospitalID { get; set; }
        public string HospitalName { get; set; }
        public string Address { get; set; }
        public string ContactNumber { get; set; }
        public string Email { get; set; }

        // Navigation
        public ICollection<Doctor>? Doctors { get; set; }
        public ICollection<User>? Users { get; set; }
    }
}
