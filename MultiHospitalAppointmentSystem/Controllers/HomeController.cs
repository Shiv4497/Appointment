using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;

namespace MultiHospitalAppointmentSystem.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Dashboard()
        {
            var role = HttpContext.Session.GetString("Role");
            var username = HttpContext.Session.GetString("UserID");

            if (string.IsNullOrEmpty(role))
                return RedirectToAction("Login", "Account");

            ViewBag.Role = role;
            ViewBag.UserID = username;
            return View();
        }
    }
}
