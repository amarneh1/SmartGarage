using SmartGarage.Application.Common.Interfaces;
using SmartGarage.Application.Features.Labors.Dtos;
using SmartGarage.Application.Features.Labors.Mappers;
using SmartGarage.Domain.Common.Results;
using SmartGarage.Domain.Identity;

using MediatR;

using Microsoft.EntityFrameworkCore;

namespace SmartGarage.Application.Features.Labors.Queries.GetLabors;

public class GetLaborsQueryHandler(IAppDbContext context)
    : IRequestHandler<GetLaborsQuery, Result<List<LaborDto>>>
{
    private readonly IAppDbContext _context = context;

    public async Task<Result<List<LaborDto>>> Handle(GetLaborsQuery query, CancellationToken ct)
    {
        var labors = await _context.Employees.AsNoTracking().Where(e => e.Role == Role.Labor).ToListAsync(ct);

        return labors.ToDtos();
    }
}