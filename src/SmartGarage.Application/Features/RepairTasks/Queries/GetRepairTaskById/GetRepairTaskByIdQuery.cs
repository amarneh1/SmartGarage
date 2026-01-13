using SmartGarage.Application.Common.Interfaces;
using SmartGarage.Application.Features.RepairTasks.Dtos;
using SmartGarage.Domain.Common.Results;

namespace SmartGarage.Application.Features.RepairTasks.Queries.GetRepairTaskById;

public sealed record GetRepairTaskByIdQuery(Guid RepairTaskId) : ICachedQuery<Result<RepairTaskDto>>
{
    public string CacheKey => $"repair-task_{RepairTaskId}";

    public TimeSpan Expiration => TimeSpan.FromMinutes(10);

    public string[] Tags => ["repair-task"];
}