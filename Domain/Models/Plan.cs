namespace Domain.Entities;

public class Plan
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Price { get; set; }
    public int DurationDays { get; set; }
    public bool IsActive { get; set; }

    public ICollection<Subscription> Subscriptions { get; set; }
}
