using SmartGarage.Application.Common.Interfaces;
using SmartGarage.Application.Features.Customers.Dtos;
using SmartGarage.Domain.Common.Results;

namespace SmartGarage.Application.Features.Customers.Queries.GetCustomerById;

public sealed record GetCustomerByIdQuery(Guid CustomerId) : ICachedQuery<Result<CustomerDto>>
{
    public string CacheKey => $"customer_{CustomerId}";

    public TimeSpan Expiration => TimeSpan.FromMinutes(10);

    public string[] Tags => ["customer"];
}