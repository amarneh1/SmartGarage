using SmartGarage.Domain.Common.Results;

using MediatR;

namespace SmartGarage.Application.Features.Customers.Commands.RemoveCustomer;

public sealed record RemoveCustomerCommand(Guid CustomerId)
    : IRequest<Result<Deleted>>;