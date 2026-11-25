using EmployeeManagement.Models;
using EmployeeManagement.Security;
using EmployeeManagement.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace EmployeeManagement.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly IEmployeeRepository _employee;
        private readonly IWebHostEnvironment _hosting;
        private readonly ILogger _logger;
        private readonly IDataProtector _protector;

        public HomeController(IEmployeeRepository employeeRepository, IWebHostEnvironment hostingEnvironment, ILogger<HomeController> logger,
            IDataProtectionProvider dataProtectionProvider, DataProtectionPurposeStrings dataProtectionPurposeStrings)
        {
            this._employee = employeeRepository;
            this._hosting = hostingEnvironment;
            this._logger = logger;
            this._protector = dataProtectionProvider.CreateProtector(dataProtectionPurposeStrings.EmployeeIdRouteValue);
        }

        [AllowAnonymous]
        public ViewResult Index()
        {
            return View(_employee.GetAllEmployees()
                            .Select(e =>
                            {
                                e.EncryptedId = _protector.Protect(e.Id.ToString());
                                return e;
                            }));
        }

        [AllowAnonymous]
        public ViewResult Details(string? id)
        {
            //throw new Exception("Error in Details View");

            _logger.LogTrace("Trace Log");
            _logger.LogDebug("Debug Log");
            _logger.LogInformation("Information Log");
            _logger.LogWarning("Warning Log");
            _logger.LogError("Error Log");
            _logger.LogCritical("Critical Log");


            int decryptedId = Convert.ToInt32(_protector.Unprotect(id.ToString()));
            Employee employee = _employee.GetEmployee(decryptedId);

            if (employee == null)
            {
                Response.StatusCode = 404;
                return View("EmployeeNotFound", decryptedId);
            }

            HomeDetailsViewModel employeeViewModel = new HomeDetailsViewModel()
            {
                Employee = _employee.GetEmployee(decryptedId),
                PageTitle = "Employee Details"
            };

            return View(employeeViewModel);
        }

        [HttpGet]
        public ViewResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(EmployeeCreateViewModel model)
        {
            string uniqueFileName = ProcessUploadedFile(model);

            Employee newEmployee = new Employee
            {
                Name = model.Name,
                Email = model.Email,
                Department = model.Department,
                PhotoPath = uniqueFileName,
            };
            _employee.Add(newEmployee);
            return RedirectToAction("details", new { id = newEmployee.Id });
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            Employee existingEmployee = _employee.GetEmployee(id);
            if (existingEmployee == null)
            {
                return NotFound();
            }
            EmployeeEditViewModel employeeEdit = new EmployeeEditViewModel
            {
                Id = id,
                Name = existingEmployee?.Name,
                Email = existingEmployee?.Email,
                Department = existingEmployee?.Department,
                ExistingPhotoPath = existingEmployee?.PhotoPath
            };
            return View(employeeEdit);
        }

        [HttpPost]
        public IActionResult Update(EmployeeEditViewModel model)
        {
            if (ModelState.IsValid)
            {
                Employee? existingEmployee = _employee.GetEmployee(model.Id);

                existingEmployee.Name = model.Name;
                existingEmployee.Email = model.Email;
                existingEmployee.Department = model.Department;
                if (model.Photos != null)
                {
                    if (model.ExistingPhotoPath != null)
                    {
                        string filePath = Path.Combine(_hosting.WebRootPath, "images", model.ExistingPhotoPath);
                        System.IO.File.Delete(filePath);
                    }
                    existingEmployee.PhotoPath = ProcessUploadedFile(model);
                }
                _employee.Update(existingEmployee);
                return RedirectToAction("Index");
            }

            return View();

        }

        private string ProcessUploadedFile(EmployeeCreateViewModel model)
        {
            string uniqueFileName = null;
            if (model.Photos != null && model.Photos.Count > 0)
            {
                foreach (IFormFile image in model.Photos)
                {
                    string folderPath = Path.Combine(_hosting.WebRootPath, "images");
                    uniqueFileName = Guid.NewGuid() + "_" + image.FileName;
                    string filePath = Path.Combine(folderPath, uniqueFileName);
                    using (FileStream fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        image.CopyTo(fileStream);
                    }
                }

            }

            return uniqueFileName;
        }
    }
}