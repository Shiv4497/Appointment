using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using MultiHospitalAppointmentSystem.Data;
using MultiHospitalAppointmentSystem.Models;

namespace MultiHospitalAppointmentSystem.Controllers
{
    public class AppointmentController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AppointmentController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ✅ GET: Book Appointment
        public IActionResult Create()
        {
            ViewBag.Doctors = _context.Doctors
                .Select(d => new SelectListItem
                {
                    Value = d.DoctorID.ToString(),
                    Text = d.FirstName + " " + d.LastName
                }).ToList();

            ViewBag.Hospitals = new SelectList(_context.Hospitals.ToList(), "HospitalID", "HospitalName");

            return View();
        }

        // ✅ POST: Book Appointment
        [HttpPost]
        public IActionResult Create(Appointment appointment)
        {
            var userIdStr = HttpContext.Session.GetString("UserID");
            if (string.IsNullOrEmpty(userIdStr))
                return RedirectToAction("Login", "Account");

            int userId = int.Parse(userIdStr);
            var user = _context.Users.FirstOrDefault(u => u.UserID == userId);
            if (user == null)
                return RedirectToAction("Login", "Account");

            var patient = _context.Patients.FirstOrDefault(p => p.Email == user.Email);
            if (patient == null)
                return RedirectToAction("Login", "Account");

            appointment.PatientID = patient.PatientID;
            appointment.Status = "Pending";
            appointment.AppointmentDateTime = appointment.AppointmentDateTime.ToLocalTime();

            _context.Appointments.Add(appointment);
            _context.SaveChanges();

            TempData["Message"] = "Appointment booked successfully.";
            return RedirectToAction("MyAppointments", "Patient");
        }

        // ✅ Patient: Cancel Appointment
        public IActionResult Cancel(int id)
        {
            var appointment = _context.Appointments.FirstOrDefault(a => a.AppointmentID == id);
            if (appointment == null)
                return NotFound();

            var userIdStr = HttpContext.Session.GetString("UserID");
            if (string.IsNullOrEmpty(userIdStr))
                return RedirectToAction("Login", "Account");

            int userId = int.Parse(userIdStr);
            var user = _context.Users.FirstOrDefault(u => u.UserID == userId);
            var patient = _context.Patients.FirstOrDefault(p => p.Email == user.Email);

            if (patient == null || appointment.PatientID != patient.PatientID)
                return Unauthorized();

            appointment.Status = "Cancelled";
            _context.SaveChanges();

            TempData["Message"] = "Appointment cancelled.";
            return RedirectToAction("MyAppointments", "Patient");
        }

        // ✅ Doctor: View My Appointments
        public IActionResult DoctorAppointments()
        {
            var userIdStr = HttpContext.Session.GetString("UserID");
            if (string.IsNullOrEmpty(userIdStr)) return RedirectToAction("Login", "Account");

            int userId = int.Parse(userIdStr);
            var user = _context.Users.FirstOrDefault(u => u.UserID == userId);
            if (user == null) return RedirectToAction("Login", "Account");

            var doctor = _context.Doctors.FirstOrDefault(d => d.Email == user.Email);
            if (doctor == null) return Unauthorized();

            var appointments = _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Hospital)
                .Where(a => a.DoctorID == doctor.DoctorID)
                .ToList();

            return View(appointments);
        }

        // ✅ Doctor: Approve Appointment
        public IActionResult Approve(int id)
        {
            var appointment = _context.Appointments.Find(id);
            if (appointment == null) return NotFound();

            appointment.Status = "Approved";
            _context.SaveChanges();

            return RedirectToAction("DoctorAppointments");
        }

        // ✅ Doctor: Reject Appointment
        public IActionResult Reject(int id)
        {
            var appointment = _context.Appointments.Find(id);
            if (appointment == null) return NotFound();

            appointment.Status = "Rejected";
            _context.SaveChanges();

            return RedirectToAction("DoctorAppointments");
        }

        // ✅ Admin: View All Appointments
        public IActionResult Index()
        {
            // Optional: Restrict to Admin role
            if (HttpContext.Session.GetString("Role") != "Admin")
                return Unauthorized();

            var appointments = _context.Appointments
                .Include(a => a.Doctor)
                .Include(a => a.Patient)
                .Include(a => a.Hospital)
                .ToList();

            return View(appointments);
        }
    }
}
