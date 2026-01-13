using SmartGarage.Application.Common.Interfaces;
using SmartGarage.Application.Features.Customers.Dtos;
using SmartGarage.Domain.Common.Results;

namespace SmartGarage.Application.Features.Customers.Queries.GetCustomers;

public sealed record GetCustomersQuery : ICachedQuery<Result<List<CustomerDto>>>
{
    public string CacheKey => "customers";
    public string[] Tags => ["customer"];

    public TimeSpan Expiration => TimeSpan.FromMinutes(10);
}