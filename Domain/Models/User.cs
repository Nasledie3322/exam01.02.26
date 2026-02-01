namespace Domain.Entities;

public class User
{
    public int Id { get; set; }
    public string FullName { get; set; }
    public string Email { get; set; } 
    public DateTime CreatedAt { get; set; }

    public ICollection<Subscription> Subscriptions { get; set; }
    public ICollection<Payment> Payments { get; set; }
    public ICollection<CourseAccess> CourseAccesses { get; set; }
}