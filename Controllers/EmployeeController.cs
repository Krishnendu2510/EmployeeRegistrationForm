
using EmployeeRegistration.Data;
using EmployeeRegistration.Models;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeRegistration.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public EmployeeController(
            ApplicationDbContext context,
            IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(Employee emp)
        {
            if (!ModelState.IsValid)
            {
                return View(emp);
            }

            if (emp.PhotoFile != null)
            {
                var extension = Path.GetExtension(
                    emp.PhotoFile.FileName).ToLowerInvariant();

                var allowedExtensions = new[]
                {
                    ".jpg", ".jpeg", ".png", ".webp"
                };

                if (!allowedExtensions.Contains(extension))
                {
                    ModelState.AddModelError(
                        "PhotoFile",
                        "Only JPG, JPEG, PNG and WEBP images are allowed.");

                    return View(emp);
                }

                if (emp.PhotoFile.Length > 5 * 1024 * 1024)
                {
                    ModelState.AddModelError(
                        "PhotoFile",
                        "Photo size must be less than 5 MB.");

                    return View(emp);
                }

                var folder = Path.Combine(
                    _environment.WebRootPath, "uploads");

                Directory.CreateDirectory(folder);

                var fileName = Guid.NewGuid().ToString()
                    + extension;

                var filePath = Path.Combine(folder, fileName);

                using (var stream = new FileStream(
                    filePath, FileMode.Create))
                {
                    emp.PhotoFile.CopyTo(stream);
                }

                emp.PhotoPath = "/uploads/" + fileName;
            }

            _context.Employees.Add(emp);
            _context.SaveChanges();

            return RedirectToAction("List");
        }

        public IActionResult List()
        {
            var employees = _context.Employees.ToList();

            return View(employees);
        }
    }
}
