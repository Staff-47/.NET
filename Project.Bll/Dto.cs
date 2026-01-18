
namespace Project.Bll;

public record CreateCustomerDto(string FullName, string Email);
public record CustomerDto(int CustomerId, string FullName, string Email);
