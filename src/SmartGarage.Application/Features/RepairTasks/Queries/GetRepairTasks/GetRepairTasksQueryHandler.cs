using SmartGarage.Application.Common.Interfaces;
using SmartGarage.Application.Features.RepairTasks.Dtos;
using SmartGarage.Application.Features.RepairTasks.Mappers;
using SmartGarage.Domain.Common.Results;

using MediatR;

using Microsoft.EntityFrameworkCore;

namespace SmartGarage.Application.Features.RepairTasks.Queries.GetRepairTasks;

public class GetRepairTasksQueryHandler(IAppDbContext context)
    : IRequestHandler<GetRepairTasksQuery, Result<List<RepairTaskDto>>>
{
    private readonly IAppDbContext _context = context;

    public async Task<Result<List<RepairTaskDto>>> Handle(GetRepairTasksQuery query, CancellationToken ct)
    {
        var repairTasks = await _context.RepairTasks.Include(rt => rt.Parts).AsNoTracking().ToListAsync(ct);

        return repairTasks.ToDtos();
    }
}