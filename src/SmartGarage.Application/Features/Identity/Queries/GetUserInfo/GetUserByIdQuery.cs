using SmartGarage.Application.Features.Identity.Dtos;
using SmartGarage.Domain.Common.Results;

using MediatR;

namespace SmartGarage.Application.Features.Identity.Queries.GetUserInfo;

public sealed record GetUserByIdQuery(string? UserId) : IRequest<Result<AppUserDto>>;