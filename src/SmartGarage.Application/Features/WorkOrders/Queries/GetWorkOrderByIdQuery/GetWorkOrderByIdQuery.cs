using SmartGarage.Application.Common.Interfaces;
using SmartGarage.Application.Features.WorkOrders.Dtos;
using SmartGarage.Domain.Common.Results;

namespace SmartGarage.Application.Features.WorkOrders.Queries.GetWorkOrderByIdQuery;

public sealed record GetWorkOrderByIdQuery(Guid WorkOrderId) : ICachedQuery<Result<WorkOrderDto>>
{
    public string CacheKey => $"work-order:{WorkOrderId}";
    public string[] Tags => ["work-order"];
    public TimeSpan Expiration => TimeSpan.FromMinutes(10);
}