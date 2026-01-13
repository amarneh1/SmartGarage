using SmartGarage.Contracts.Common;

namespace SmartGarage.Client.Models;

public class SpotModel
{
    public Spot Spot { get; set; }
    public List<AvailabilitySlotModel> Slots { get; set; } = [];
}