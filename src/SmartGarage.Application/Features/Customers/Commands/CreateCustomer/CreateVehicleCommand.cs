using MediatR;
using SmartGarage.Application.Features.Customers.Dtos;
using SmartGarage.Domain.Common.Results;

namespace SmartGarage.Application.Features.Customers.Commands.CreateCustomer;
public sealed record CreateVehicleCommand(
 string Make,
 string Model,
 int Year,
 string LicensePlate) : IRequest<Result<VehicleDto>>;