using SmartGarage.Application.Features.Billing.Dtos;
using SmartGarage.Domain.Common.Results;

using MediatR;

namespace SmartGarage.Application.Features.Billing.Commands.IssueInvoice;

public sealed record IssueInvoiceCommand(Guid WorkOrderId) : IRequest<Result<InvoiceDto>>;