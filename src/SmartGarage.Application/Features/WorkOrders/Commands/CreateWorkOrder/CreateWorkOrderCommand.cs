using SmartGarage.Application.Features.WorkOrders.Dtos;
using SmartGarage.Domain.Common.Results;
using SmartGarage.Domain.WorkOrders.Enums;

using MediatR;

namespace SmartGarage.Application.Features.WorkOrders.Commands.CreateWorkOrder;

public sealed record CreateWorkOrderCommand(
    Spot Spot,
    Guid VehicleId,
    DateTimeOffset StartAt,
    List<Guid> RepairTaskIds,
    Guid? LaborId)
: IRequest<Result<WorkOrderDto>>;