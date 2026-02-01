namespace Application.DTOs;

public class SubscriptionDto
{
    public int Id{get;set;}
    public int UserId{get;set;}
    public int PlanId{get;set;}
    public DateTime StartDate{get;set;}=DateTime.UtcNow;
    public DateTime EndDate{get;set;}
    public Enum Status{get;set;}
    public DateTime CreatedAt{get;set;}
}