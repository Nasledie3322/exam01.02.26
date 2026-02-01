using Microsoft.AspNetCore.Mvc;
using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using WebApi.Responses;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PlansController : ControllerBase
{
    private readonly IPlanService _planService;

    public PlansController(IPlanService planService)
    {
        _planService = planService;
    }

    [HttpGet]
    public async Task<Response<List<Plan>>> GetPlans()
    {
        return await _planService.GetPlans();
    }

    [HttpGet("{id}")]
    public async Task<Response<Plan>> GetPlanById(int id)
    {
        return await _planService.GetPlanById(id);
    }

    [HttpPost]
    public async Task<Response<string>> AddPlan(AddPlanDto dto)
    {
        return await _planService.Add(dto);
    }

    [HttpPut("{id}")]
    public async Task<Response<string>> UpdatePlan(int id, UpdatePlanDto dto)
    {
        return await _planService.Update(id, dto);
    }

    [HttpDelete("{id}")]
    public async Task<Response<string>> DeletePlan(int id)
    {
        return await _planService.Delete(id);
    }
}
