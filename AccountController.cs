using Microsoft.AspNetCore.Mvc;
using RegistrationApp.Models;

namespace RegistrationApp.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(Registration model)
        {
            if (ModelState.IsValid)
            {
                return View("Success", model);
            }

            return View(model);
        }
    }
}