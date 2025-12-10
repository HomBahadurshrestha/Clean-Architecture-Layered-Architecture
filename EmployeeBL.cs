using System.Collections.Generic;
using System.Linq;
using MyApp.DAL;
using MyApp.Models;

namespace MyApp.BLL
{
    public class EmployeeBL
    {
        private EmployeeDAL _employeeDAL;

        public EmployeeBL()
        {
            _employeeDAL = new EmployeeDAL(); // dependency
        }

        public List<Employee> GetAllEmployees()
        {
            var list = _employeeDAL.GetEmployees();

            // Apply business logic (Example)
            return list.Where(e => e.Salary >= 25000).ToList();
        }
    }
}
