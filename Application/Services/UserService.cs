using System.Net;
using Microsoft.EntityFrameworkCore;
using AutoMapper;
using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Data;
using WebApi.Responses;

namespace Application.Services;

public class UserService(ApplicationDbContext dbContext, IMapper mapper) : IUserService
{
    private readonly ApplicationDbContext _dbContext = dbContext;
    private readonly IMapper _mapper = mapper;

    public async Task<Response<string>> Add(AddUserDto userDto)
    {
        var user = _mapper.Map<User>(userDto);
        await _dbContext.Users.AddAsync(user);
        await _dbContext.SaveChangesAsync();
        return new Response<string>(HttpStatusCode.OK, "User added successfully!");
    }

    public async Task<Response<string>> Update(int id, UpdateUserDto userDto)
    {
        var user = await _dbContext.Users.FindAsync(id);
        if (user == null)
            return new Response<string>(HttpStatusCode.NotFound, "User not found!");

        _mapper.Map(userDto, user);
        await _dbContext.SaveChangesAsync();
        return new Response<string>(HttpStatusCode.OK, "User updated successfully!");
    }

    public async Task<Response<string>> Delete(int id)
    {
        var user = await _dbContext.Users.FindAsync(id);
        if (user == null)
            return new Response<string>(HttpStatusCode.NotFound, "User not found!");

        _dbContext.Users.Remove(user);
        await _dbContext.SaveChangesAsync();
        return new Response<string>(HttpStatusCode.OK, "User deleted successfully!");
    }

    public async Task<Response<List<User>>> GetUsers()
    {
        var users = await _dbContext.Users.ToListAsync();
        return new Response<List<User>>(HttpStatusCode.OK, "Users retrieved", users);
    }

    public async Task<Response<User>> GetUserById(int id)
    {
        var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Id == id);
        if (user == null)
            return new Response<User>(HttpStatusCode.NotFound, "User not found!");

        return new Response<User>(HttpStatusCode.OK, "User retrieved", user);
    }
}
