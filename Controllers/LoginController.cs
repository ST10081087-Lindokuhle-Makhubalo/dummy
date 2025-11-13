using ABC_RETAIL.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace ABC_RETAIL.Controllers
{
    public class LoginController : Controller
    {
        private readonly LoginDbContext _context;

        public LoginController(LoginDbContext context)
        {
            _context = context;
        }

        // GET: /Login
        public IActionResult Index() => View();

        // POST: /Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                ViewBag.Error = "Username and password are required";
                return View();
            }

            var passwordHash = ComputeHash(password);

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == username && u.PasswordHash == passwordHash);

            if (user == null)
            {
                ViewBag.Error = "Invalid username or password";
                return View();
            }

            // Role-based redirection
            if (user.Role == "Admin")
                return RedirectToAction("Index", "AdminDashboard");
            else
                return RedirectToAction("Index", "CustomerDashboard");
        }

        // GET: /Register
        public IActionResult Register() => View();

        // POST: /Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(User model, string passwordConfirm)
        {
            if (!ModelState.IsValid)
                return View(model);

            if (model.PasswordHash != passwordConfirm)
            {
                ViewBag.Error = "Passwords do not match";
                return View(model);
            }

            // Check if username or email exists
            if (await _context.Users.AnyAsync(u => u.Username == model.Username))
            {
                ViewBag.Error = "Username already taken";
                return View(model);
            }
            if (await _context.Users.AnyAsync(u => u.Email == model.Email))
            {
                ViewBag.Error = "Email already registered";
                return View(model);
            }

            model.PasswordHash = ComputeHash(model.PasswordHash);
            model.Role = "Customer"; // default role

            _context.Users.Add(model);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index", "Login");
        }

        // Simple SHA256 hash
        private string ComputeHash(string input)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input));
            return Convert.ToBase64String(bytes);
        }
    }
}
