using System;
using System.Collections.Generic;
using System.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace EmployeeManagement.Models
{
    public class SQLEmployeeRepository : IEmployeeRepository
    {
        private readonly AppDbContext _context;
        private readonly ILogger _logger;

        public SQLEmployeeRepository(AppDbContext context, ILogger<SQLEmployeeRepository> logger)
        {
            this._context = context;
            this._logger = logger;
        }

        public Employee? GetEmployee(int? id)
        {
            _logger.LogTrace("Trace Log");
            _logger.LogDebug("Debug Log");
            _logger.LogInformation("Information Log");
            _logger.LogWarning("Warning Log");
            _logger.LogError("Error Log");
            _logger.LogCritical("Critical Log");

            return _context.Employees.Find(id);
        }

        public Employee Add(Employee employee)
        {
            _context.Add(employee);
            _context.SaveChanges();
            return employee;
        }
        public Employee? Update(Employee employeeChanges)
        {
            //var employee = _context.Employees.Attach(employeeChanges);
            //employee.State = Microsoft.EntityFrameworkCore.EntityState.Modified;
            //_context.SaveChanges();
            //return employeeChanges;

            _context.Update(employeeChanges);
            var state = _context.Entry(employeeChanges).State;
            _context.SaveChanges();
            return employeeChanges;
        }

        public Employee Delete(int id)
        {

            Employee employee = _context.Employees.Find(id) ?? throw new Exception("Employee not found.");

            _context.Remove(employee);
            _context.SaveChanges();

            return employee;
        }

        public IEnumerable<Employee> GetAllEmployees()
        {
            return _context.Employees;
        }
    }
}
