using Domain.Entities;
using WebApi.Responses;

namespace Application.Interfaces;

public interface IPlanService
{
    Task<Response<string>> Add(AddPlanDto planDto);
    Task<Response<string>> Update(int planId, UpdatePlanDto planDto);
    Task<Response<string>> Delete(int planId);
    Task<Response<List<Plan>>> GetPlans();
    Task<Response<Plan>> GetPlanById(int planId);
}
