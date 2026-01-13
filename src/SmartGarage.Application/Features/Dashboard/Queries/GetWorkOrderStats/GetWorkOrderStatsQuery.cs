using SmartGarage.Application.Features.Dashboard.Dtos;
using SmartGarage.Domain.Common.Results;

using MediatR;

namespace SmartGarage.Application.Features.Dashboard.Queries.GetWorkOrderStats;

public sealed record GetWorkOrderStatsQuery(DateOnly Date) : IRequest<Result<TodayWorkOrderStatsDto>>;