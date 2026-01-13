using Microsoft.AspNetCore.SignalR;

namespace SmartGarage.Infrastructure.RealTime;

public sealed class WorkOrderHub : Hub
{
    public const string HubUrl = "/hubs/workorders";
}