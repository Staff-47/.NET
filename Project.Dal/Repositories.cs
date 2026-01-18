
using Dapper;
using Microsoft.Data.SqlClient;
using Project.Domain;

namespace Project.Dal;

public class CustomerRepository : ICustomerRepository
{
    private readonly SqlConnection _connection;
    private readonly SqlTransaction _transaction;

    public CustomerRepository(SqlConnection connection, SqlTransaction transaction)
    {
        _connection = connection;
        _transaction = transaction;
    }

    public async Task<int> CreateAsync(Customer customer)
    {
        var sql = @"INSERT INTO Customer (FullName, Email)
                    VALUES (@FullName, @Email);
                    SELECT CAST(SCOPE_IDENTITY() as int);";

        return await _connection.QuerySingleAsync<int>(sql, customer, _transaction);
    }

    public async Task<Customer?> GetByIdAsync(int id)
    {
        return await _connection.QueryFirstOrDefaultAsync<Customer>(
            "SELECT * FROM Customer WHERE CustomerId=@id",
            new { id },
            _transaction);
    }
}

public class UnitOfWork : IUnitOfWork, IDisposable
{
    private readonly SqlConnection _connection;
    private readonly SqlTransaction _transaction;

    public ICustomerRepository Customers { get; }

    public UnitOfWork(string connectionString)
    {
        _connection = new SqlConnection(connectionString);
        _connection.Open();
        _transaction = _connection.BeginTransaction();

        Customers = new CustomerRepository(_connection, _transaction);
    }

    public Task CommitAsync() => Task.Run(() => _transaction.Commit());
    public Task RollbackAsync() => Task.Run(() => _transaction.Rollback());

    public void Dispose() => _connection.Dispose();
}
