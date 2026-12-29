
using EmployeeAPI.Models;

namespace EmployeeAPI.Services;

public class EmployeeService
{
    private readonly List<Employee> employees = new()
    {
        new Employee
        {
            Id = 1,
            Name = "Vijay",
            Department = "IT",
            Salary = 30000
        }
    };

    public List<Employee> GetAll()
    {
        return employees;
    }

    public Employee? GetById(int id)
    {
        return employees.FirstOrDefault(e => e.Id == id);
    }

    public Employee Add(Employee employee)
    {
        employee.Id = employees.Count == 0
            ? 1
            : employees.Max(e => e.Id) + 1;

        employees.Add(employee);

        return employee;
    }

    public bool Update(int id, Employee updatedEmployee)
    {
        var employee = GetById(id);

        if (employee == null)
            return false;

        employee.Name = updatedEmployee.Name;
        employee.Department = updatedEmployee.Department;
        employee.Salary = updatedEmployee.Salary;

        return true;
    }

    public bool Delete(int id)
    {
        var employee = GetById(id);

        if (employee == null)
            return false;

        employees.Remove(employee);

        return true;
    }
}
