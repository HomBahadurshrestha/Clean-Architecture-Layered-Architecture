using System;
using MyApp.BLL;
using MyApp.Models;

class Program
{
    static void Main()
    {
        EmployeeBL employeeBL = new EmployeeBL();

        var employees = employeeBL.GetAllEmployees();

        Console.WriteLine("Employees (Salary >= 25000):");
        foreach (Employee emp in employees)
        {
            Console.WriteLine($"ID: {emp.Id}, Name: {emp.Name}, Salary: {emp.Salary}");
        }

        Console.ReadLine();
    }
}
