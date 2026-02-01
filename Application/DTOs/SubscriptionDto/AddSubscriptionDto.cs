public class AddSubscriptionDto
{
    public int UserId{get;set;}
    public int PlanId{get;set;}
    public DateTime StartDate{get;set;}
    public DateTime EndDate{get;set;}
    public Enum Status{get;set;}
    public DateTime CreatedAt{get;set;}
}