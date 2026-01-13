using SmartGarage.Domain.Common.Results;

using MediatR;

namespace SmartGarage.Application.Features.Identity.Queries.GenerateTokens;

public record GenerateTokenQuery(
    string Email,
    string Password) : IRequest<Result<TokenResponse>>;