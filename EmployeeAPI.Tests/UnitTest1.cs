
using EmployeeAPI.Models;
using EmployeeAPI.Services;

namespace EmployeeAPI.Tests;

public class EmployeeServiceTests
{
    [Fact]
    public void GetAll_ReturnsEmployees()
    {
        var service = new EmployeeService();

        var result = service.GetAll();

        Assert.NotEmpty(result);
    }

    [Fact]
    public void GetById_ReturnsEmployee()
    {
        var service = new EmployeeService();

        var result = service.GetById(1);

        Assert.NotNull(result);
        Assert.Equal("Vijay", result.Name);
    }

    [Fact]
    public void Add_CreatesEmployee()
    {
        var service = new EmployeeService();

        var employee = new Employee
        {
            Name = "Ravi",
            Department = "HR",
            Salary = 25000
        };

        var result = service.Add(employee);

        Assert.Equal("Ravi", result.Name);
        Assert.Equal(2, result.Id);
    }

    [Fact]
    public void Update_ChangesEmployee()
    {
        var service = new EmployeeService();

        var updatedEmployee = new Employee
        {
            Name = "Vijay Updated",
            Department = "HR",
            Salary = 40000
        };

        var result = service.Update(1, updatedEmployee);

        Assert.True(result);
        Assert.Equal("Vijay Updated", service.GetById(1)!.Name);
    }

    [Fact]
    public void Delete_RemovesEmployee()
    {
        var service = new EmployeeService();

        var result = service.Delete(1);

        Assert.True(result);
        Assert.Null(service.GetById(1));
    }

    [Fact]
    public void GetById_InvalidId_ReturnsNull()
    {
        var service = new EmployeeService();

        var result = service.GetById(100);

        Assert.Null(result);
    }
}
