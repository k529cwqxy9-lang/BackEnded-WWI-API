namespace WWI.WebAPI.Data.DTOs;

public class DeliveryDTO
{
    public int OrderId { get; set; }

    public string Status { get; set; } = string.Empty;

    public DateOnly? ConfirmedDeliveryDate { get; set; }

    public DateOnly? ExpectedDeliveryDate { get; set; }
}
