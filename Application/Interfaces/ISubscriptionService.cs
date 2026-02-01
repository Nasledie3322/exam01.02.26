using Domain.Entities;
using WebApi.Responses;

namespace Application.Interfaces;
public interface ISubscriptionService
{
    Task<Response<string>> Add(AddSubscriptionDto subscriptionDto);
    Task<Response<string>> Update(int subscriptionId, UpdateSubscriptionDto subscriptionDto);
    Task<Response<string>> Delete(int subscriptionId);
    Task<Response<List<Subscription>>> GetSubscriptions();
    Task<Response<Subscription>> GetSubscriptionById(int subscriptionId);
}
