using SmartGarage.Application.Features.Billing.Dtos;
using SmartGarage.Domain.Common.Results;

using MediatR;

namespace SmartGarage.Application.Features.Billing.Queries.GetInvoicePdf;

public sealed record GetInvoicePdfQuery(Guid InvoiceId) : IRequest<Result<InvoicePdfDto>>
{
}