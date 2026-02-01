using Microsoft.AspNetCore.Mvc;
using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using WebApi.Responses;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CourseAccessesController : ControllerBase
{
    private readonly ICourseAccessService _courseAccessService;

    public CourseAccessesController(ICourseAccessService courseAccessService)
    {
        _courseAccessService = courseAccessService;
    }

    [HttpGet]
    public async Task<Response<List<CourseAccess>>> GetCourseAccesses()
    {
        return await _courseAccessService.GetCourseAccesses();
    }

    [HttpGet("{id}")]
    public async Task<Response<CourseAccess>> GetCourseAccessById(int id)
    {
        return await _courseAccessService.GetCourseAccessById(id);
    }

    [HttpPost]
    public async Task<Response<string>> AddCourseAccess(AddCourseAccessDto dto)
    {
        return await _courseAccessService.Add(dto);
    }

    [HttpPut("{id}")]
    public async Task<Response<string>> UpdateCourseAccess(int id, UpdateCourseAccessDto dto)
    {
        return await _courseAccessService.Update(id, dto);
    }

    [HttpDelete("{id}")]
    public async Task<Response<string>> DeleteCourseAccess(int id)
    {
        return await _courseAccessService.Delete(id);
    }
}
