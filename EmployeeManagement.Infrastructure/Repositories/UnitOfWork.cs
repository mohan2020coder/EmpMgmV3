using EmployeeManagement.Core.Entities;
using EmployeeManagement.Core.Interfaces;
using EmployeeManagement.Infrastructure.Data;

namespace EmployeeManagement.Infrastructure.Repositories;

public sealed class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _dbContext;
    private readonly Lazy<IRepository<Department>> _departments;
    private readonly Lazy<IRepository<Designation>> _designations;
    private readonly Lazy<IRepository<Employee>> _employees;

    public UnitOfWork(AppDbContext dbContext)
    {
        ArgumentNullException.ThrowIfNull(dbContext);

        _dbContext = dbContext;
        _departments = new Lazy<IRepository<Department>>(
            () => new EfRepository<Department>(_dbContext));
        _designations = new Lazy<IRepository<Designation>>(
            () => new EfRepository<Designation>(_dbContext));
        _employees = new Lazy<IRepository<Employee>>(
            () => new EfRepository<Employee>(_dbContext));
    }

    public IRepository<Department> Departments => _departments.Value;

    public IRepository<Designation> Designations => _designations.Value;

    public IRepository<Employee> Employees => _employees.Value;

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<IUnitOfWorkTransaction> BeginTransactionAsync(
        CancellationToken cancellationToken = default)
    {
        var transaction = await _dbContext.Database
            .BeginTransactionAsync(cancellationToken);

        return new EfUnitOfWorkTransaction(transaction);
    }
}
