using Microsoft.AspNetCore.Mvc;
using JobBoardPlatform.Models;
using JobBoardPlatform.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Http;

namespace JobBoardPlatform.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Account/Register
        public IActionResult Register()
        {
            return View();
        }

        // POST: /Account/Register
        [HttpPost]
        public IActionResult Register(User user)
        {
            if (ModelState.IsValid)
            {
                // Hash password
                user.PasswordHash = ComputeSha256Hash(user.PasswordHash);

                // Save to DB
                _context.Users.Add(user);
                _context.SaveChanges();

                return RedirectToAction("Login");
            }

            return View(user);
        }

        // GET: /Account/Login
        public IActionResult Login()
        {
            return View();
        }

        // POST: /Account/Login
        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            var hashedPassword = ComputeSha256Hash(password);
            var user = _context.Users
                .FirstOrDefault(u => u.Email == email && u.PasswordHash == hashedPassword);

            if (user != null)
            {
                HttpContext.Session.SetInt32("UserId", user.Id);
                HttpContext.Session.SetString("UserRole", user.Role);
                HttpContext.Session.SetString("UserName", user.FullName);
                // Set EmployerId if Employer
                if (user.Role == "Employer")
                    HttpContext.Session.SetInt32("EmployerId", user.Id);

                // Role-based redirection
                if (user.Role == "Admin")
                    return RedirectToAction("Dashboard", "Admin");
                else if (user.Role == "Employer")
                    return RedirectToAction("Home", "Employer");
                else
                    return RedirectToAction("Home", "JobSeeker");
            }

            ViewBag.Error = "Invalid email or password";
            return View();
        }

        // GET: /Account/Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        // Helper: SHA256 Hashing
        private string ComputeSha256Hash(string rawData)
        {
            using (var sha256 = SHA256.Create())
            {
                var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(rawData));
                var builder = new StringBuilder();
                foreach (var b in bytes)
                    builder.Append(b.ToString("x2"));
                return builder.ToString();
            }
        }
    }
}
