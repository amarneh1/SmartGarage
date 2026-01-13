using SmartGarage.Domain.Common.Results;

using MediatR;

namespace SmartGarage.Application.Features.WorkOrders.Commands.AssignLabor;

public sealed record AssignLaborCommand(Guid WorkOrderId, Guid LaborId) : IRequest<Result<Updated>>;