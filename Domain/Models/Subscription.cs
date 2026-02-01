namespace Domain.Entities;

public enum SubscriptionStatus { Active, Expired, Canceled }

public class Subscription
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int PlanId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public DateTime CreatedAt { get; set; }
        public SubscriptionStatus Status { get; set; }
        public User User { get; set; }
    public Plan Plan { get; set; }
}
