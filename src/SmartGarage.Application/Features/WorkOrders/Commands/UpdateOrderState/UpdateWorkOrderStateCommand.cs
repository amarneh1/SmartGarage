using SmartGarage.Domain.Common.Results;
using SmartGarage.Domain.WorkOrders.Enums;

using MediatR;

namespace SmartGarage.Application.Features.WorkOrders.Commands.UpdateOrderState;

public sealed record UpdateWorkOrderStateCommand(
    Guid WorkOrderId,
    WorkOrderState State) : IRequest<Result<Updated>>;