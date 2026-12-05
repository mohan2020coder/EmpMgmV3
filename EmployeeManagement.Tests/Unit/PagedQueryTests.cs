using EmployeeManagement.Application.Models;

namespace EmployeeManagement.Tests.Unit;

public sealed class PagedQueryTests
{
    [Fact]
    public void Normalize_ResetsInvalidValuesToDefaults()
    {
        var query = new DepartmentQuery
        {
            PageNumber = 0,
            PageSize = 0
        };

        query.Normalize();

        Assert.Equal(1, query.PageNumber);
        Assert.Equal(PagedQuery.DefaultPageSize, query.PageSize);
    }

    [Fact]
    public void Normalize_ClampsPageSizeToMaximum()
    {
        var query = new DepartmentQuery
        {
            PageNumber = 3,
            PageSize = 1000
        };

        query.Normalize();

        Assert.Equal(3, query.PageNumber);
        Assert.Equal(PagedQuery.MaxPageSize, query.PageSize);
    }
}
