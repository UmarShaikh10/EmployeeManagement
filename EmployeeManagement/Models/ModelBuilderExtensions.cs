using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Models
{
    public static class ModelBuilderExtensions
    {
        public static void Seed(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Employee>().HasData(
               new Employee
               {
                   Id = 1,
                   Name = "Umar",
                   Email = "umar.s@gmail.com",
                   Department = Departments.IT
               },
               new Employee
               {
                   Id = 2,
                   Name = "Abdullah",
                   Email = "abdullah.shaikh@gmail.com",
                   Department = Departments.Finance
               }
               );
        }
    }
}
