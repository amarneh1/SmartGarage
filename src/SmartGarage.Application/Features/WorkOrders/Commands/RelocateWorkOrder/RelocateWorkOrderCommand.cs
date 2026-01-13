using SmartGarage.Domain.Common.Results;
using SmartGarage.Domain.WorkOrders.Enums;

using MediatR;

namespace SmartGarage.Application.Features.WorkOrders.Commands.RelocateWorkOrder;

public sealed record RelocateWorkOrderCommand(
    Guid WorkOrderId,
    DateTimeOffset NewStartAt,
    Spot NewSpot) : IRequest<Result<Updated>>;