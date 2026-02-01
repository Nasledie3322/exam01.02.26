using System.Net;
using Microsoft.EntityFrameworkCore;
using AutoMapper;
using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Data;
using WebApi.Responses;
namespace Application.Services;


public class SubscriptionService(ApplicationDbContext dbContext, IMapper mapper) : ISubscriptionService
{
    private readonly ApplicationDbContext _dbContext = dbContext;
    private readonly IMapper _mapper = mapper;

    public async Task<Response<string>> Add(AddSubscriptionDto subscriptionDto)
    {
        var subscription = _mapper.Map<Subscription>(subscriptionDto);
        await _dbContext.Subscriptions.AddAsync(subscription);
        await _dbContext.SaveChangesAsync();
        return new Response<string>(HttpStatusCode.OK, "Subscription added successfully!");
    }



    public async Task<Response<string>> Update(int subscriptionId, UpdateSubscriptionDto subscriptionDto)
    {
        var subscription = await _dbContext.Subscriptions.FindAsync(subscriptionId);
        if (subscription == null)
            return new Response<string>(HttpStatusCode.NotFound, "Subscription not found!");

        _mapper.Map(subscriptionDto, subscription);
        await _dbContext.SaveChangesAsync();
        return new Response<string>(HttpStatusCode.OK, "Subscription updated successfully!");
    }



    public async Task<Response<string>> Delete(int subscriptionId)
    {
        var subscription = await _dbContext.Subscriptions.FindAsync(subscriptionId);
        if (subscription == null)
            return new Response<string>(HttpStatusCode.NotFound, "Subscription not found!");

        _dbContext.Subscriptions.Remove(subscription);
        await _dbContext.SaveChangesAsync();
        return new Response<string>(HttpStatusCode.OK, "Subscription deleted successfully!");
    }



    public async Task<Response<List<Subscription>>> GetSubscriptions()
    {
        var subscriptions = await _dbContext.Subscriptions.ToListAsync();
        return new Response<List<Subscription>>(HttpStatusCode.OK, "Subscriptions retrieved", subscriptions);
    }



    public async Task<Response<Subscription>> GetSubscriptionById(int subscriptionId)
    {
        var subscription = await _dbContext.Subscriptions.FirstOrDefaultAsync(s => s.Id == subscriptionId);
        if (subscription == null)
            return new Response<Subscription>(HttpStatusCode.NotFound, "Subscription not found!");

        return new Response<Subscription>(HttpStatusCode.OK, "Subscription retrieved", subscription);
    }
}
