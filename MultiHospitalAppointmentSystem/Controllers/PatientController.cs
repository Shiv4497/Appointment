using Microsoft.AspNetCore.Mvc;
using MultiHospitalAppointmentSystem.Data;
using MultiHospitalAppointmentSystem.Models;

public class PatientController : Controller
{
    private readonly ApplicationDbContext _context;

    public PatientController(ApplicationDbContext context) => _context = context;

    public IActionResult Register() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Register(Patient patient)
    {
        if (!ModelState.IsValid)
            return View(patient);

        _context.Patients.Add(patient);
        _context.SaveChanges();
        return RedirectToAction("Login", "Account");
    }
}
