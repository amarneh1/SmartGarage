

using SmartGarage.Application.Common.Interfaces;
using SmartGarage.Application.Features.Customers.Dtos;
using SmartGarage.Application.Features.Customers.Mappers;
using SmartGarage.Domain.Common.Results;

using MediatR;

using Microsoft.EntityFrameworkCore;

namespace SmartGarage.Application.Features.Customers.Queries.GetCustomers;

public class GetCustomersQueryHandler(IAppDbContext context
    )
    : IRequestHandler<GetCustomersQuery, Result<List<CustomerDto>>>
{
    private readonly IAppDbContext _context = context;

    public async Task<Result<List<CustomerDto>>> Handle(GetCustomersQuery query, CancellationToken ct)
    {
        var customers = await _context.Customers.Include(c => c.Vehicles).AsNoTracking().ToListAsync(ct);

        return customers.ToDtos();
    }
}