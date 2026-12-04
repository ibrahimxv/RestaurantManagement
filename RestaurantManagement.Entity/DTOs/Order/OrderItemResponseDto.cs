namespace RestaurantManagement.Entity.DTOs.Order;

public class OrderItemResponseDto
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = null!;
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public decimal SubTotal => Quantity * UnitPrice;
}
