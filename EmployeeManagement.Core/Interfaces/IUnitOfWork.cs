using EmployeeManagement.Core.Entities;

namespace EmployeeManagement.Core.Interfaces;

public interface IUnitOfWork
{
    IRepository<Department> Departments { get; }

    IRepository<Designation> Designations { get; }

    IRepository<Employee> Employees { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    Task<IUnitOfWorkTransaction> BeginTransactionAsync(
        CancellationToken cancellationToken = default);
}
