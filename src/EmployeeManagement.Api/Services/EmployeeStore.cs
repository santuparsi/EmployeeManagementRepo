using EmployeeManagement.Api.Models;

namespace EmployeeManagement.Api.Services;

// Thread-safe, process-local data for a cost-free training lab.
public sealed class EmployeeStore
{
    private readonly object _gate = new();
    private readonly Dictionary<int, Employee> _employees = new()
    {
        [1] = new Employee(1, "Ananya Rao", "ananya@example.com", "Engineering"),
        [2] = new Employee(2, "Ravi Kumar", "ravi@example.com", "Operations"),
        [3] = new Employee(2, "Sumit Kumar", "sumit@example.com", "finance")
    };
    private int _nextId = 3;

    public IReadOnlyList<Employee> GetAll()
    {
        lock (_gate)
            return _employees.Values
    .OrderBy(employee => employee.Name)
    .ThenBy(employee => employee.Id)
    .ToArray();
    }

    public Employee? GetById(int id)
    {
        lock (_gate)
            return _employees.GetValueOrDefault(id);
    }

    public Employee Create(EmployeeRequest request)
    {
        lock (_gate)
        {
            var employee = new Employee(_nextId++, request.Name.Trim(), request.Email.Trim(), request.Department.Trim());
            _employees.Add(employee.Id, employee);
            return employee;
        }
    }

    public Employee? Update(int id, EmployeeRequest request)
    {
        lock (_gate)
        {
            if (!_employees.ContainsKey(id)) return null;
            var employee = new Employee(id, request.Name.Trim(), request.Email.Trim(), request.Department.Trim());
            _employees[id] = employee;
            return employee;
        }
    }

    public bool Delete(int id)
    {
        lock (_gate)
            return _employees.Remove(id);
    }
}
