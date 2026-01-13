using SmartGarage.Contracts.Common;

namespace SmartGarage.Contracts.Requests.WorkOrders;

public class RelocateWorkOrderRequest
{
    public DateTimeOffset NewStartAtUtc { get; set; }
    public Spot NewSpot { get; set; }
}