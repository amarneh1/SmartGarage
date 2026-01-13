using SmartGarage.Contracts.Common;

namespace SmartGarage.Contracts.Requests.WorkOrders;

public class UpdateWorkOrderStateRequest
{
    public WorkOrderState State { get; set; }
}