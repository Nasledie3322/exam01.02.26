using System.Net;
using Microsoft.EntityFrameworkCore;
using AutoMapper;
using Domain.Entities;
using Application.Interfaces;
using WebApi.Responses;
using Infrastructure.Data;

namespace Application.Services;

    public class PlanService(IMapper mapper, ApplicationDbContext dbContext) : IPlanService
{
        private readonly IMapper _mapper = mapper;
private readonly ApplicationDbContext _dbContext = dbContext;

    public async Task<Response<string>> Add(AddPlanDto planDto)
    {
        var plan = _mapper.Map<Plan>(planDto);
             await _dbContext.Plans.AddAsync(plan);
        await _dbContext.SaveChangesAsync();
        return new Response<string>(HttpStatusCode.OK, "Plan added successfully!");
    }



    public async Task<Response<string>> Update(int planId, UpdatePlanDto planDto)
    {
        var plan = await _dbContext.Plans.FindAsync(planId);
        if (plan == null)
            return new Response<string>(HttpStatusCode.NotFound, "Plan not found!");

 _mapper.Map(planDto, plan);
        await _dbContext.SaveChangesAsync();
             return new Response<string>(HttpStatusCode.OK, "Plan updated successfully!");
    }



    public async Task<Response<string>> Delete(int planId)
    {
          var plan = await _dbContext.Plans.FindAsync(planId);
        if (plan == null)
            return new Response<string>(HttpStatusCode.NotFound, "Plan not found!");

        _dbContext.Plans.Remove(plan);
await _dbContext.SaveChangesAsync();
        return new Response<string>(HttpStatusCode.OK, "Plan deleted successfully!");
    }


    public async Task<Response<List<Plan>>> GetPlans()
    {
        var plans = await _dbContext.Plans.ToListAsync();
        return new Response<List<Plan>>(HttpStatusCode.OK, "Plans retrieved", plans);
    }




    public async Task<Response<Plan>> GetPlanById(int planId)
    {
        var plan = await _dbContext.Plans.FirstOrDefaultAsync(p => p.Id == planId);
        if (plan == null)
    return new Response<Plan>(HttpStatusCode.NotFound, "Plan not found!");
        return new Response<Plan>(HttpStatusCode.OK, "Plan retrieved", plan);
    }
}
