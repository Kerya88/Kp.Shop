namespace Kp.Shop.Ticket.Models.ApiDtos;

public class RedeemRequest
{
    public long EventId { get; set; }
    public string SourceSystem { get; set; } = string.Empty;
    public DateTimeOffset OccurredAt { get; set; }
    public long OrderId { get; set; }
    public long OrderItemId { get; set; }
    public long? ServiceUnitId { get; set; }
    public long? ExternalServiceId { get; set; }
    public string Status { get; set; } = "closed";
    public Dictionary<string, object?> Payload { get; set; } = [];
}
