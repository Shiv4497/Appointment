using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MultiHospitalAppointmentSystem.Data;
using MultiHospitalAppointmentSystem.Models;

namespace MultiHospitalAppointmentSystem.Controllers
{
    public class ScheduleController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ScheduleController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ✅ GET: /Schedule
        public IActionResult Index()
        {
            var schedules = _context.Schedules
                .Include(s => s.Doctor)
                .Include(s => s.Hospital)
                .ToList();

            return View(schedules);
        }

        // ✅ GET: /Schedule/Create
        public IActionResult Create()
        {
            ViewBag.Doctors = new SelectList(_context.Doctors.ToList(), "DoctorID", "FirstName");
            ViewBag.Hospitals = new SelectList(_context.Hospitals.ToList(), "HospitalID", "HospitalName");
            return View();
        }

        // ✅ POST: /Schedule/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Schedule schedule)
        {
            if (ModelState.IsValid)
            {
                _context.Schedules.Add(schedule);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Doctors = new SelectList(_context.Doctors.ToList(), "DoctorID", "FirstName", schedule.DoctorID);
            ViewBag.Hospitals = new SelectList(_context.Hospitals.ToList(), "HospitalID", "HospitalName", schedule.HospitalID);
            return View(schedule);
        }

        // ✅ GET: /Schedule/Edit/{id}
        public IActionResult Edit(int id)
        {
            var schedule = _context.Schedules.Find(id);
            if (schedule == null) return NotFound();

            ViewBag.Doctors = new SelectList(_context.Doctors.ToList(), "DoctorID", "FirstName", schedule.DoctorID);
            ViewBag.Hospitals = new SelectList(_context.Hospitals.ToList(), "HospitalID", "HospitalName", schedule.HospitalID);
            return View(schedule);
        }

        // ✅ POST: /Schedule/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Schedule schedule)
        {
            if (ModelState.IsValid)
            {
                _context.Schedules.Update(schedule);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Doctors = new SelectList(_context.Doctors.ToList(), "DoctorID", "FirstName", schedule.DoctorID);
            ViewBag.Hospitals = new SelectList(_context.Hospitals.ToList(), "HospitalID", "HospitalName", schedule.HospitalID);
            return View(schedule);
        }

        // ✅ GET: /Schedule/Delete/{id}
        public IActionResult Delete(int id)
        {
            var schedule = _context.Schedules
                .Include(s => s.Doctor)
                .Include(s => s.Hospital)
                .FirstOrDefault(s => s.ScheduleID == id);

            if (schedule == null) return NotFound();

            return View(schedule);
        }

        // ✅ POST: /Schedule/Delete/{id}
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var schedule = _context.Schedules.Find(id);
            if (schedule != null)
            {
                _context.Schedules.Remove(schedule);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
