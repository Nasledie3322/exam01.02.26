namespace Domain.Entities;

public enum PaymentStatus { Paid, Pending, Failed }

public class Payment
{
    public int Id { get; set; }
    public int UserId { get; set; }
        public int SubscriptionId { get; set; }
    public int Amount { get; set; }
    public DateTime PaidAt { get; set; }
    public PaymentStatus Status { get; set; }
    public string Provider { get; set; }
         public string ExternalReference { get; set; }
         public User User { get; set; }
     public Subscription Subscription { get; set; }

}
