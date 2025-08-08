namespace MultiHospitalAppointmentSystem.Models
{
    public class Role
    {
        public int RoleID { get; set; }
        public string RoleName { get; set; }

        // Navigation
        public ICollection<User>? Users { get; set; }
    }
}
