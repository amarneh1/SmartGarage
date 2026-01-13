using SmartGarage.Domain.Common.Results;

using MediatR;

namespace SmartGarage.Application.Features.Identity.Queries.RefreshTokens;

public record RefreshTokenQuery(string RefreshToken, string ExpiredAccessToken) : IRequest<Result<TokenResponse>>;