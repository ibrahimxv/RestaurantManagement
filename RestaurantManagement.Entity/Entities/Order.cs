using RestaurantManagement.Entity.Enums;

namespace RestaurantManagement.Entity.Entities;

public class Order : BaseEntity
{
    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = new Customer();
    public DateTime OrderDate { get; set; }
    public OrderStatus Status { get; set; }
    public decimal TotalAmount { get; set; }
    public List<OrderItem> OrderItem { get; set; } = new List<OrderItem>();
}
