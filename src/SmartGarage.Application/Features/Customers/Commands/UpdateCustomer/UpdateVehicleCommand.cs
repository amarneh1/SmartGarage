using SmartGarage.Application.Features.Customers.Dtos;
using SmartGarage.Domain.Common.Results;

using MediatR;

namespace SmartGarage.Application.Features.Customers.Commands.UpdateCustomer;

public sealed record UpdateVehicleCommand(
 Guid? VehicleId,
 string Make,
 string Model,
 int Year,
 string LicensePlate) : IRequest<Result<Updated>>;