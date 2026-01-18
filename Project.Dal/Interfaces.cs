
using Project.Domain;

namespace Project.Dal;

public interface ICustomerRepository
{
    Task<int> CreateAsync(Customer customer);
    Task<Customer?> GetByIdAsync(int id);
}

public interface IUnitOfWork
{
    ICustomerRepository Customers { get; }
    Task CommitAsync();
    Task RollbackAsync();
}
