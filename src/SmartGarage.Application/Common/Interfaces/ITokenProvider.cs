using System.Security.Claims;

using SmartGarage.Application.Features.Identity;
using SmartGarage.Application.Features.Identity.Dtos;
using SmartGarage.Domain.Common.Results;

namespace SmartGarage.Application.Common.Interfaces;

public interface ITokenProvider
{
    Task<Result<TokenResponse>> GenerateJwtTokenAsync(AppUserDto user, CancellationToken ct = default);

    ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);
}