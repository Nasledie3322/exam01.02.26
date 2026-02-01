using Application.DTOs;
using Domain.Entities;
using WebApi.Responses;

namespace Application.Interfaces;
public interface ICourseService
{
    Task<Response<string>> Add(AddCourseDto courseDto);
    Task<Response<string>> Update(int courseId, UpdateCourseDto courseDto);
    Task<Response<string>> Delete(int courseId);
    Task<Response<List<Course>>> GetCourses();
    Task<Response<Course>> GetCourseById(int courseId);
}

