public class UpdatePaymentDto
{
    public int Id {get;set;}
    public int UserId{get;set;}
    public int SubscriptionId{get;set;}
    public int Amount{get;set;}
    public DateTime PaidAt{get;set;}
    public Enum Status{get;set;}
    public string Provider{get;set;}
    public string ExternalReference{get;set;}
}
