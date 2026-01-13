using SmartGarage.Application.Features.RepairTasks.Dtos;
using SmartGarage.Domain.Common.Results;
using SmartGarage.Domain.RepairTasks.Enums;

using MediatR;

namespace SmartGarage.Application.Features.RepairTasks.Commands.CreateRepairTask;

public sealed record CreateRepairTaskCommand(
    string? Name,
    decimal LaborCost,
    RepairDurationInMinutes? EstimatedDurationInMins,
    List<CreateRepairTaskPartCommand> Parts
) : IRequest<Result<RepairTaskDto>>;