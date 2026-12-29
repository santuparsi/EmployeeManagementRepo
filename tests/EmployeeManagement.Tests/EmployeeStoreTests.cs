using EmployeeManagement.Api.Models;
using EmployeeManagement.Api.Services;
using Xunit;

namespace EmployeeManagement.Tests;

public class EmployeeStoreTests
{
    private readonly EmployeeStore _store = new();
    private static EmployeeRequest Sample(string name = "Priya Sharma") => new()
    {
        Name = name, Email = "priya@example.com", Department = "Finance"
    };

    [Fact]
    public void GetAll_ReturnsSeedEmployees() => Assert.Equal(2, _store.GetAll().Count);

    [Fact]
    public void GetById_ReturnsExistingEmployee() => Assert.Equal("Ananya Rao", _store.GetById(1)?.Name);

    [Fact]
    public void GetById_ReturnsNullForUnknownId() => Assert.Null(_store.GetById(999));

    [Fact]
    public void Create_AssignsIdAndStoresEmployee()
    {
        var employee = _store.Create(Sample());
        Assert.Equal(3, employee.Id);
        Assert.Equal(employee, _store.GetById(employee.Id));
    }

    [Fact]
    public void Update_ReplacesEmployeeAndPreservesId()
    {
        var result = _store.Update(1, Sample("Updated Name"));
        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
        Assert.Equal("Updated Name", _store.GetById(1)?.Name);
    }

    [Fact]
    public void Update_ReturnsNullForUnknownId() => Assert.Null(_store.Update(999, Sample()));

    [Fact]
    public void Delete_RemovesEmployee()
    {
        Assert.True(_store.Delete(1));
        Assert.Null(_store.GetById(1));
    }

    [Fact]
    public void Delete_ReturnsFalseForUnknownId() => Assert.False(_store.Delete(999));
}
