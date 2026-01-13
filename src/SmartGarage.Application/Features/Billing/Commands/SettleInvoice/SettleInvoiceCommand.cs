using SmartGarage.Domain.Common.Results;

using MediatR;

namespace SmartGarage.Application.Features.Billing.Commands.SettleInvoice;

public sealed record SettleInvoiceCommand(Guid InvoiceId) : IRequest<Result<Success>>;