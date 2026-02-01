using Microsoft.AspNetCore.Mvc;
using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using WebApi.Responses;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CoursesController : ControllerBase
{
    private readonly ICourseService _courseService;

    public CoursesController(ICourseService courseService)
    {
        _courseService = courseService;
    }

    [HttpGet]
    public async Task<Response<List<Course>>> GetCourses()
    {
        return await _courseService.GetCourses();
    }

    [HttpGet("{id}")]
    public async Task<Response<Course>> GetCourseById(int id)
    {
        return await _courseService.GetCourseById(id);
    }

    [HttpPost]
    public async Task<Response<string>> AddCourse(AddCourseDto dto)
    {
        return await _courseService.Add(dto);
    }

    [HttpPut("{id}")]
    public async Task<Response<string>> UpdateCourse(int id, UpdateCourseDto dto)
    {
        return await _courseService.Update(id, dto);
    }

    [HttpDelete("{id}")]
    public async Task<Response<string>> DeleteCourse(int id)
    {
        return await _courseService.Delete(id);
    }
}
