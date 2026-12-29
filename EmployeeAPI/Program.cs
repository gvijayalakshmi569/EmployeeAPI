
using EmployeeAPI.Models;
using EmployeeAPI.Services;
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<EmployeeService>();
var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

List<Employee> employees = new()
{
    new Employee
    {
        Id = 1,
        Name = "Vijay",
        Department = "IT",
        Salary = 30000
    }
};
app.MapGet("/", () =>
{
    return "Welcome to Employee Management API";
});
// GET All Employees
app.MapGet("/employees", () => employees);

// GET Employee by ID
app.MapGet("/employees/{id}", (int id) =>
{
    var employee = employees.FirstOrDefault(e => e.Id == id);

    return employee is not null
        ? Results.Ok(employee)
        : Results.NotFound();
});

// POST Create Employee
app.MapPost("/employees", (Employee employee) =>
{
    employee.Id = employees.Count == 0
        ? 1
        : employees.Max(e => e.Id) + 1;

    employees.Add(employee);

    return Results.Created(
        $"/employees/{employee.Id}",
        employee);
});

// PUT Update Employee
app.MapPut("/employees/{id}", (int id, Employee updatedEmployee) =>
{
    var employee = employees.FirstOrDefault(e => e.Id == id);

    if (employee is null)
        return Results.NotFound();

    employee.Name = updatedEmployee.Name;
    employee.Department = updatedEmployee.Department;
    employee.Salary = updatedEmployee.Salary;

    return Results.Ok(employee);
});

// DELETE Employee
app.MapDelete("/employees/{id}", (int id) =>
{
    var employee = employees.FirstOrDefault(e => e.Id == id);

    if (employee is null)
        return Results.NotFound();

    employees.Remove(employee);

    return Results.Ok("Employee deleted successfully");
});

app.Run();
