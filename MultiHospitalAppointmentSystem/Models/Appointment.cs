using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MultiHospitalAppointmentSystem.Models
{
    public class Appointment
    {
        [Key]
        public int AppointmentID { get; set; }

        public int PatientID { get; set; }
        [ForeignKey("PatientID")]
        public Patient Patient { get; set; }

        public int DoctorID { get; set; }
        [ForeignKey("DoctorID")]
        public Doctor Doctor { get; set; }

        public int HospitalID { get; set; }
        [ForeignKey("HospitalID")]
        public Hospital Hospital { get; set; }

        public DateTime AppointmentDateTime { get; set; }

        public string Status { get; set; }  // Pending, Confirmed, Cancelled

        public string ReasonForVisit { get; set; }
    }
}
