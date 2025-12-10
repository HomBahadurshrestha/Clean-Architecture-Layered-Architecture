using System.Collections.Generic;
using MyApp.Models;

namespace MyApp.DAL
{
    public class EmployeeDAL
    {
        public List<Employee> GetEmployees()
        {
            // Normally this comes from a database
            return new List<Employee>
            {
                new Employee { Id = 1, Name = "Ram", Salary = 25000 },
                new Employee { Id = 2, Name = "Sita", Salary = 30000 },
                new Employee { Id = 3, Name = "Hari", Salary = 22000 }
            };
        }
    }
}
