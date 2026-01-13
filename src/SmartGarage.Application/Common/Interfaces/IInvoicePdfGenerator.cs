using SmartGarage.Domain.WorkOrders.Billing;

namespace SmartGarage.Application.Common.Interfaces;

public interface IInvoicePdfGenerator
{
    byte[] Generate(Invoice invoice);
}