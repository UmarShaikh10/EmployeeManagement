using System.Collections.Generic;
using System.Linq;

namespace EmployeeManagement.Models
{
    public class MockEmployeeRepository : IEmployeeRepository
    {
        private List<Employee> employees;
        public MockEmployeeRepository()
        {
            employees = new List<Employee>
            {
                new Employee { Id = 1, Email = "umar@gmail.com", Department = Departments.IT },
                new Employee { Id = 2, Email = "rahul@gmail.com", Department = Departments.HR },
                new Employee { Id = 3, Email = "amit@gmail.com", Department = Departments.Finance }
            };
        }

        public Employee? GetEmployee(int? id)
        {
            return employees.FirstOrDefault(e=>e.Id == id);
        }

        public IEnumerable<Employee> GetAllEmployees()
        {
            return employees.ToList();
        }

        public Employee Add(Employee employee)
        {
            employee.Id = employees.Max(e => e.Id) + 1;
            employees.Add(employee);
            return employee;
        }

        public Employee? Update(Employee employeeChanges)
        {
            Employee? employee = employees.FirstOrDefault(employee => employee.Id == employeeChanges.Id);
            if (employee != null)
            {
                employee.Name = employeeChanges.Name;
                employee.Email = employeeChanges.Email;
                employee.Department = employeeChanges.Department;
            }
            return employee;
        }

        public Employee? Delete(int id)
        {
            Employee? employee = employees.FirstOrDefault(employee => employee.Id == id);
            if (employee != null)
            {
                employees.Remove(employee);
            }
            return employee;
        }
    }
}
