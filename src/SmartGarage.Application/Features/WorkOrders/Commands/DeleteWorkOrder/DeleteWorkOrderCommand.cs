using SmartGarage.Domain.Common.Results;

using MediatR;

namespace SmartGarage.Application.Features.WorkOrders.Commands.DeleteWorkOrder;

public sealed record DeleteWorkOrderCommand(Guid WorkOrderId) : IRequest<Result<Deleted>>;