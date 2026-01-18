
using AutoMapper;
using Project.Dal;
using Project.Domain;

namespace Project.Bll;

public interface ICustomerService
{
    Task<CustomerDto> CreateAsync(CreateCustomerDto dto);
    Task<CustomerDto> GetAsync(int id);
}

public class CustomerService : ICustomerService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public CustomerService(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<CustomerDto> CreateAsync(CreateCustomerDto dto)
    {
        var entity = _mapper.Map<Customer>(dto);
        var id = await _uow.Customers.CreateAsync(entity);
        await _uow.CommitAsync();
        entity.CustomerId = id;
        return _mapper.Map<CustomerDto>(entity);
    }

    public async Task<CustomerDto> GetAsync(int id)
    {
        var entity = await _uow.Customers.GetByIdAsync(id);
        if (entity == null) throw new NotFoundException("Customer not found");
        return _mapper.Map<CustomerDto>(entity);
    }
}
