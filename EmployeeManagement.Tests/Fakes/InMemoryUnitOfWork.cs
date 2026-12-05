using EmployeeManagement.Core.Entities;
using EmployeeManagement.Core.Interfaces;

namespace EmployeeManagement.Tests.Fakes;

public sealed class InMemoryUnitOfWork : IUnitOfWork
{
    public InMemoryUnitOfWork(
        IEnumerable<Department>? departments = null,
        IEnumerable<Designation>? designations = null,
        IEnumerable<Employee>? employees = null)
    {
        DepartmentRepository = new InMemoryRepository<Department>(departments);
        DesignationRepository = new InMemoryRepository<Designation>(designations);
        EmployeeRepository = new InMemoryRepository<Employee>(employees);
    }

    public InMemoryRepository<Department> DepartmentRepository { get; }

    public InMemoryRepository<Designation> DesignationRepository { get; }

    public InMemoryRepository<Employee> EmployeeRepository { get; }

    public IRepository<Department> Departments => DepartmentRepository;

    public IRepository<Designation> Designations => DesignationRepository;

    public IRepository<Employee> Employees => EmployeeRepository;

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult(0);
    }

    public Task<IUnitOfWorkTransaction> BeginTransactionAsync(
        CancellationToken cancellationToken = default)
    {
        return Task.FromResult<IUnitOfWorkTransaction>(
            new InMemoryUnitOfWorkTransaction());
    }

    private sealed class InMemoryUnitOfWorkTransaction : IUnitOfWorkTransaction
    {
        public bool IsCommitted { get; private set; }

        public bool IsRolledBack { get; private set; }

        public Task CommitAsync(CancellationToken cancellationToken = default)
        {
            IsCommitted = true;
            return Task.CompletedTask;
        }

        public Task RollbackAsync(CancellationToken cancellationToken = default)
        {
            IsRolledBack = true;
            return Task.CompletedTask;
        }

        public ValueTask DisposeAsync()
        {
            return ValueTask.CompletedTask;
        }
    }
}
