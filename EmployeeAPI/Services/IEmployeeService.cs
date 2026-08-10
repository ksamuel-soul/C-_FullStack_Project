using EmployeeAPI.Models;
namespace EmployeeAPI.Services;
public interface IEmployeeService{
    List<Employee> GetAll();
    Employee? GetById(int id);
    Employee Add(Employee employee);
    Employee? Update(int id, Employee employee);
    bool Delete(int id);
}