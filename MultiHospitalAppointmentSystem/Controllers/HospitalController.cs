using Microsoft.AspNetCore.Mvc;
using MultiHospitalAppointmentSystem.Data;
using MultiHospitalAppointmentSystem.Models;

namespace MultiHospitalAppointmentSystem.Controllers
{
    public class HospitalController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HospitalController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Hospital
        public IActionResult Index()
        {
            var hospitals = _context.Hospitals.ToList();
            return View(hospitals);
        }

        // GET: /Hospital/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Hospital/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Hospital hospital)
        {
            if (ModelState.IsValid)
            {
                _context.Hospitals.Add(hospital);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(hospital);
        }

        // GET: /Hospital/Edit/{id}
        public IActionResult Edit(int id)
        {
            var hospital = _context.Hospitals.Find(id);
            if (hospital == null)
                return NotFound();

            return View(hospital);
        }

        // POST: /Hospital/Edit/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Hospital hospital)
        {
            if (ModelState.IsValid)
            {
                _context.Hospitals.Update(hospital);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(hospital);
        }

        // GET: /Hospital/Delete/{id}
        public IActionResult Delete(int id)
        {
            var hospital = _context.Hospitals.Find(id);
            if (hospital == null)
                return NotFound();

            return View(hospital);
        }

        // POST: /Hospital/Delete/{id}
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var hospital = _context.Hospitals.Find(id);
            if (hospital != null)
            {
                _context.Hospitals.Remove(hospital);
                _context.SaveChanges();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
