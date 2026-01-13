using SmartGarage.Application.Common.Interfaces;
using SmartGarage.Application.Features.RepairTasks.Dtos;
using SmartGarage.Domain.Common.Results;

namespace SmartGarage.Application.Features.RepairTasks.Queries.GetRepairTasks;

public sealed record GetRepairTasksQuery() : ICachedQuery<Result<List<RepairTaskDto>>>
{
    public string CacheKey => "repair-tasks";

    public TimeSpan Expiration => TimeSpan.FromMinutes(10);

    public string[] Tags => ["repair-tasks"];
}