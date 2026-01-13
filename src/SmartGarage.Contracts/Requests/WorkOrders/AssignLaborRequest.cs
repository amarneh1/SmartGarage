using System.ComponentModel.DataAnnotations;

namespace SmartGarage.Contracts.Requests.WorkOrders;

public class AssignLaborRequest
{
    [Required(ErrorMessage = "LaborId is required.")]
    public string LaborId { get; set; } = string.Empty;
}