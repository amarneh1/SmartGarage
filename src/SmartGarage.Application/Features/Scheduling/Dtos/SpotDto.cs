using SmartGarage.Domain.WorkOrders.Enums;

namespace SmartGarage.Application.Features.Scheduling.Dtos;

public class SpotDto
{
    public Spot Spot { get; set; }
    public List<AvailabilitySlotDto> Slots { get; set; } = [];
}