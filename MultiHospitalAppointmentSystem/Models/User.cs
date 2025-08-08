namespace MultiHospitalAppointmentSystem.Models
{
    public class User
    {
        public int UserID { get; set; }
        public int HospitalID { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public int RoleID { get; set; }
        public string Email { get; set; }

        // Navigation
        public Hospital? Hospital { get; set; }
        public Role? Role { get; set; }
    }
}
