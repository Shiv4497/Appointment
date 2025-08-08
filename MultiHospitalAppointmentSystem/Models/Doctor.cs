namespace MultiHospitalAppointmentSystem.Models
{
    public class Doctor
    {
        public int DoctorID { get; set; }
        public int HospitalID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Specialization { get; set; }
        public string ContactNumber { get; set; }
        public string Email { get; set; }
        public string Designation { get; set; }

        // Navigation
        public Hospital? Hospital { get; set; }
        public ICollection<Schedule>? Schedules { get; set; }
        public ICollection<Appointment>? Appointments { get; set; }
    }
}
