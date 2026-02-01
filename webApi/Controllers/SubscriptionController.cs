using Microsoft.AspNetCore.Mvc;
using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using WebApi.Responses;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SubscriptionsController : ControllerBase
{
    private readonly ISubscriptionService _subscriptionService;

    public SubscriptionsController(ISubscriptionService subscriptionService)
    {
        _subscriptionService = subscriptionService;
    }

    [HttpGet]
    public async Task<Response<List<Subscription>>> GetSubscriptions()
    {
        return await _subscriptionService.GetSubscriptions();
    }

    [HttpGet("{id}")]
    public async Task<Response<Subscription>> GetSubscriptionById(int id)
    {
        return await _subscriptionService.GetSubscriptionById(id);
    }

    [HttpPost]
    public async Task<Response<string>> AddSubscription(AddSubscriptionDto dto)
    {
        return await _subscriptionService.Add(dto);
    }

    [HttpPut("{id}")]
    public async Task<Response<string>> UpdateSubscription(int id, UpdateSubscriptionDto dto)
    {
        return await _subscriptionService.Update(id, dto);
    }

    [HttpDelete("{id}")]
    public async Task<Response<string>> DeleteSubscription(int id)
    {
        return await _subscriptionService.Delete(id);
    }
}
    