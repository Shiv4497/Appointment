using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MultiHospitalAppointmentSystem.Data;
using MultiHospitalAppointmentSystem.Models;

namespace MultiHospitalAppointmentSystem.Controllers
{
    public class DoctorController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DoctorController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ✅ GET: /Doctor
        public IActionResult Index()
        {
            var doctors = _context.Doctors.Include(d => d.Hospital).ToList();
            return View(doctors);
        }

        // ✅ GET: /Doctor/Create
        public IActionResult Create()
        {
            ViewBag.Hospitals = new SelectList(_context.Hospitals.ToList(), "HospitalID", "HospitalName");
            return View();
        }

        // ✅ POST: /Doctor/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Doctor doctor)
        {
            if (ModelState.IsValid)
            {
                _context.Doctors.Add(doctor);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Hospitals = new SelectList(_context.Hospitals.ToList(), "HospitalID", "HospitalName");
            return View(doctor);
        }

        // ✅ GET: /Doctor/Edit/{id}
        public IActionResult Edit(int id)
        {
            var doctor = _context.Doctors.Find(id);
            if (doctor == null)
                return NotFound();

            ViewBag.Hospitals = new SelectList(_context.Hospitals.ToList(), "HospitalID", "HospitalName");
            return View(doctor);
        }

        // ✅ POST: /Doctor/Edit/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Doctor doctor)
        {
            if (ModelState.IsValid)
            {
                _context.Doctors.Update(doctor);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Hospitals = new SelectList(_context.Hospitals.ToList(), "HospitalID", "HospitalName");
            return View(doctor);
        }

        // ✅ GET: /Doctor/Delete/{id}
        public IActionResult Delete(int id)
        {
            var doctor = _context.Doctors
                .Include(d => d.Hospital)
                .FirstOrDefault(d => d.DoctorID == id);

            if (doctor == null)
                return NotFound();

            return View(doctor);
        }

        // ✅ POST: /Doctor/Delete/{id}
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var doctor = _context.Doctors.Find(id);
            if (doctor != null)
            {
                _context.Doctors.Remove(doctor);
                _context.SaveChanges();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
