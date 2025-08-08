using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using MultiHospitalAppointmentSystem.Data;
using System.Linq;

namespace MultiHospitalAppointmentSystem.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ✅ Admin Dashboard - Summary Stats
        public IActionResult Dashboard()
        {
            ViewBag.TotalPatients = _context.Patients.Count();
            ViewBag.TotalDoctors = _context.Doctors.Count();
            ViewBag.TotalHospitals = _context.Hospitals.Count();
            ViewBag.TotalAppointments = _context.Appointments.Count();

            return View();
        }

        // ✅ List all users with role and hospital info
        public IActionResult Users()
        {
            var users = _context.Users
                .Include(u => u.Role)
                .Include(u => u.Hospital)
                .ToList();

            return View(users);
        }

        // ✅ List all appointments with details
        public IActionResult Appointments()
        {
            var appointments = _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .Include(a => a.Hospital)
                .ToList();

            return View(appointments);
        }

        // ✅ Reports: Appointments per hospital, doctor, and status
        public IActionResult Report()
        {
            var hospitalReport = _context.Appointments
                .Include(a => a.Hospital)
                .GroupBy(a => a.Hospital.HospitalName)
                .Select(g => new
                {
                    HospitalName = g.Key,
                    Count = g.Count()
                }).ToList();

            var doctorReport = _context.Appointments
                .Include(a => a.Doctor)
                .GroupBy(a => a.Doctor.FirstName)
                .Select(g => new
                {
                    DoctorName = g.Key,
                    Count = g.Count()
                }).ToList();

            var statusReport = _context.Appointments
                .GroupBy(a => a.Status)
                .Select(g => new
                {
                    Status = g.Key,
                    Count = g.Count()
                }).ToList();

            ViewBag.HospitalReport = hospitalReport;
            ViewBag.DoctorReport = doctorReport;
            ViewBag.StatusReport = statusReport;

            return View();
        }

        // 🔐 Optional: Restrict all actions to Admins only
        /*
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var role = HttpContext.Session.GetString("Role");
            if (role != "Admin")
            {
                context.Result = RedirectToAction("Login", "Account");
            }
            base.OnActionExecuting(context);
        }
        */
    }
}
