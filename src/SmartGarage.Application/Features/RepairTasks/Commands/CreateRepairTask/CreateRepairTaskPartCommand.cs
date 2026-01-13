using SmartGarage.Domain.Common.Results;

using MediatR;

namespace SmartGarage.Application.Features.RepairTasks.Commands.CreateRepairTask;

public sealed record CreateRepairTaskPartCommand(
    string Name,
    decimal Cost,
    int Quantity
) : IRequest<Result<Success>>;