namespace RestaurantManagement.Entity.DTOs.Customer;

public class CustomerResponseDto
{
    public int Id { get; set; }
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string FullName => $"{FirstName} {LastName}";
    public string Email { get; set; } = null!; 
    public string Phone { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
}
