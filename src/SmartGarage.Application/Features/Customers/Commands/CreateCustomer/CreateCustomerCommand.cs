using MediatR;
using SmartGarage.Application.Features.Customers.Dtos;
using SmartGarage.Domain.Common.Results;

namespace SmartGarage.Application.Features.Customers.Commands.CreateCustomer;

public sealed record CreateCustomerCommand(
    string Name,
    string PhoneNumber,
    string Email,
    List<CreateVehicleCommand> Vehicles

) : IRequest<Result<CustomerDto>>;