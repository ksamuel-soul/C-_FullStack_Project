using EmployeeAPI.Data;
using EmployeeAPI.Models;

namespace EmployeeAPI.Services;

public class EmployeeService : IEmployeeService
{
    private readonly EmployeeDbContext context;

    public EmployeeService(EmployeeDbContext context)
    {
        this.context = context;
    }

    public List<Employee> GetAll()
    {
        return context.Employees.ToList();
    }

    public Employee? GetById(int id)
    {
        return context.Employees.Find(id);
    }

    public Employee Add(Employee employee)
    {
        context.Employees.Add(employee);
        context.SaveChanges();

        return employee;
    }

    public Employee? Update(
        int id,
        Employee employee)
    {
        var existing =
            context.Employees.Find(id);

        if (existing == null)
        {
            return null;
        }

        existing.Name = employee.Name;
        existing.Department = employee.Department;
        existing.Salary = employee.Salary;

        context.SaveChanges();

        return existing;
    }

    public bool Delete(int id)
    {
        var employee =
            context.Employees.Find(id);

        if (employee == null)
        {
            return false;
        }

        context.Employees.Remove(employee);

        context.SaveChanges();

        return true;
    }
}