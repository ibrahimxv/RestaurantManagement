namespace RestaurantManagement.Entity.DTOs.Order;

public class CreateOrderItemDto
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}
