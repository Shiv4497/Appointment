using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MultiHospitalAppointmentSystem.Models
{
    public class Schedule
    {
        [Key]
        public int ScheduleID { get; set; }

        [Required]
        public int DoctorID { get; set; }

        [Required]
        public int HospitalID { get; set; }

        [Required]
        public DayOfWeek DayOfWeek { get; set; }

        [Required]
        public TimeSpan StartTime { get; set; }

        [Required]
        public TimeSpan EndTime { get; set; }

        // Navigation
        [ForeignKey("DoctorID")]
        public Doctor Doctor { get; set; }

        [ForeignKey("HospitalID")]
        public Hospital Hospital { get; set; }
    }
}
