using System.Net;
using Microsoft.EntityFrameworkCore;
using AutoMapper;
using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Data;
using WebApi.Responses;
namespace Application.Services;




public class CourseService(ApplicationDbContext dbContext, IMapper mapper) : ICourseService
{
    private readonly ApplicationDbContext _dbContext = dbContext;
    private readonly IMapper _mapper = mapper;

    public async Task<Response<string>> Add(AddCourseDto courseDto)
    {
        var course = _mapper.Map<Course>(courseDto);
        await _dbContext.Courses.AddAsync(course);
        await _dbContext.SaveChangesAsync();
        return new Response<string>(HttpStatusCode.OK, "Course added successfully!");
    }




    public async Task<Response<string>> Update(int id, UpdateCourseDto courseDto)
    {
        var course = await _dbContext.Courses.FindAsync(id);
        if (course == null)
            return new Response<string>(HttpStatusCode.NotFound, "Course not found!");

        _mapper.Map(courseDto, course);
        await _dbContext.SaveChangesAsync();
        return new Response<string>(HttpStatusCode.OK, "Course updated successfully!");
    }


    public async Task<Response<string>> Delete(int id)
    {
        var course = await _dbContext.Courses.FindAsync(id);
        if (course == null)
            return new Response<string>(HttpStatusCode.NotFound, "Course not found!");

        _dbContext.Courses.Remove(course);
        await _dbContext.SaveChangesAsync();
        return new Response<string>(HttpStatusCode.OK, "Course deleted successfully!");
    }


    public async Task<Response<List<Course>>> GetCourses()
    {
        var courses = await _dbContext.Courses.ToListAsync();
        return new Response<List<Course>>(HttpStatusCode.OK, "Courses retrieved", courses);
    }



    public async Task<Response<Course>> GetCourseById(int id)
    {
        var course = await _dbContext.Courses.FirstOrDefaultAsync(c => c.Id == id);
        if (course == null)
            return new Response<Course>(HttpStatusCode.NotFound, "Course not found!");

        return new Response<Course>(HttpStatusCode.OK, "Course retrieved", course);
    }
}
