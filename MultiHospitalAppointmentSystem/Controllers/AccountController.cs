using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using MultiHospitalAppointmentSystem.Data;
using MultiHospitalAppointmentSystem.Models;
using MultiHospitalAppointmentSystem.ViewModels;

namespace MultiHospitalAppointmentSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Account/Login
        public IActionResult Login()
        {
            return View();
        }

        // POST: /Account/Login
        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = _context.Users
                    .Include(u => u.Role)
                    .FirstOrDefault(u => u.Username == model.Username && u.Password == model.Password);

                if (user != null)
                {
                    var role = user.Role.RoleName;

                    // Store session data
                    HttpContext.Session.SetString("UserID", user.UserID.ToString());
                    HttpContext.Session.SetString("Role", role);
                    HttpContext.Session.SetString("Username", user.Username);

                    // Role-based redirection
                    if (role == "Admin")
                        return RedirectToAction("Dashboard", "Admin");
                    else if (role == "Doctor")
                        return RedirectToAction("Dashboard", "Doctor");
                    else if (role == "Patient")
                        return RedirectToAction("Dashboard", "Patient");

                    return RedirectToAction("Login");
                }

                ViewBag.Message = "Invalid username or password.";
            }

            return View(model);
        }

        // GET: /Account/Register
        public IActionResult Register()
        {
            ViewBag.Hospitals = new SelectList(_context.Hospitals.ToList(), "HospitalID", "HospitalName");
            return View();
        }

        // POST: /Account/Register
        [HttpPost]
        public IActionResult Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var patientRole = _context.Roles.FirstOrDefault(r => r.RoleName == "Patient");
                if (patientRole == null)
                    return BadRequest("Patient role not found.");

                var user = new User
                {
                    Username = model.Username,
                    Password = model.Password,
                    Email = model.Email,
                    HospitalID = model.HospitalID,
                    RoleID = patientRole.RoleID
                };

                _context.Users.Add(user);
                _context.SaveChanges();

                // ✅ After saving, get the UserID
                var createdUserId = user.UserID;

                // ✅ Add patient profile
                var patient = new Patient
                {
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    ContactNumber = model.ContactNumber,
                    Email = model.Email,
                    DateOfBirth = model.DateOfBirth,
                    Address = model.Address
                };

                _context.Patients.Add(patient);
                _context.SaveChanges();

                return RedirectToAction("Login");
            }

            ViewBag.Hospitals = new SelectList(_context.Hospitals.ToList(), "HospitalID", "HospitalName", model.HospitalID);
            return View(model);
        }


        // GET: /Account/Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
