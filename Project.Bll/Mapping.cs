
using AutoMapper;
using Project.Domain;

namespace Project.Bll;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<CreateCustomerDto, Customer>();
        CreateMap<Customer, CustomerDto>();
    }
}
