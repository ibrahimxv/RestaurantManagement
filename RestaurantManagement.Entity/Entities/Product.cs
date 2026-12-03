namespace RestaurantManagement.Entity.Entities;

public class Product : BaseEntity
{
    public string Name { get; set; } = null!;
    public string Description { get; set; } = null!;
    public int Stock { get; set; }
    public decimal Price { get; set; }
    public int CategoryId { get; set; }
    public Category Category { get; set; } = new Category();
    public DateTime CreatedAt { get; set; }
    public bool IsActive { get; set; }
    public List<OrderItem> OrderItem { get; set; } = new List<OrderItem>();
}
