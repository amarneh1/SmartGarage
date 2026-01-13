using SmartGarage.Application.Common.Interfaces;
using SmartGarage.Application.Features.Billing.Dtos;
using SmartGarage.Domain.Common.Results;

namespace SmartGarage.Application.Features.Billing.Queries.GetInvoiceById;

public sealed record GetInvoiceByIdQuery(Guid InvoiceId) : ICachedQuery<Result<InvoiceDto>>
{
    public string CacheKey => $"invoice_{InvoiceId}";

    public TimeSpan Expiration => TimeSpan.FromMinutes(10);

    public string[] Tags => ["invoice"];
}