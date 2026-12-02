namespace WWI.WebAPI.Data.DTOs;

public class OrderDetailsDTO
{
    public int OrderId { get; set; }

    public DateOnly OrderDate { get; set; }

    public List<OrderLineDTO> OrderLines { get; set; } = new();
}
