using System.Net;
using Microsoft.EntityFrameworkCore;
using AutoMapper;
using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Data;
using WebApi.Responses;
namespace Application.Services;



public class CourseAccessService(ApplicationDbContext dbContext, IMapper mapper) : ICourseAccessService
{
    private readonly ApplicationDbContext _dbContext = dbContext;
    private readonly IMapper _mapper = mapper;

    public async Task<Response<string>> Add(AddCourseAccessDto courseAccessDto)
    {
        var courseAccess = _mapper.Map<CourseAccess>(courseAccessDto);
        await _dbContext.CourseAccesses.AddAsync(courseAccess);
        await _dbContext.SaveChangesAsync();
        return new Response<string>(HttpStatusCode.OK, "CourseAccess added successfully!");
    }


    public async Task<Response<string>> Update(int courseAccessId, UpdateCourseAccessDto courseAccessDto)
    {
        var courseAccess = await _dbContext.CourseAccesses.FindAsync(courseAccessId);
        if (courseAccess == null)
            return new Response<string>(HttpStatusCode.NotFound, "CourseAccess not found!");

        _mapper.Map(courseAccessDto, courseAccess);
        await _dbContext.SaveChangesAsync();
        return new Response<string>(HttpStatusCode.OK, "CourseAccess updated successfully!");
    }



    public async Task<Response<string>> Delete(int courseAccessId)
    {
        var courseAccess = await _dbContext.CourseAccesses.FindAsync(courseAccessId);
        if (courseAccess == null)
            return new Response<string>(HttpStatusCode.NotFound, "CourseAccess not found!");

        _dbContext.CourseAccesses.Remove(courseAccess);
        await _dbContext.SaveChangesAsync();
        return new Response<string>(HttpStatusCode.OK, "CourseAccess deleted successfully!");
    }



    public async Task<Response<List<CourseAccess>>> GetCourseAccesses()
    {
        var courseAccesses = await _dbContext.CourseAccesses.ToListAsync();
        return new Response<List<CourseAccess>>(HttpStatusCode.OK, "CourseAccesses retrieved", courseAccesses);
    }



    public async Task<Response<CourseAccess>> GetCourseAccessById(int courseAccessId)
    {
        var courseAccess = await _dbContext.CourseAccesses.FirstOrDefaultAsync(ca => ca.Id == courseAccessId);
        if (courseAccess == null)
            return new Response<CourseAccess>(HttpStatusCode.NotFound, "CourseAccess not found!");

        return new Response<CourseAccess>(HttpStatusCode.OK, "CourseAccess retrieved", courseAccess);
    }
}
