using Domain.Entities;
using WebApi.Responses;

namespace Application.Interfaces;

public interface IUserService
{
    Task<Response<string>> Add(AddUserDto userDto);
    Task<Response<string>> Update(int id, UpdateUserDto userDto);
    Task<Response<string>> Delete(int id);
    Task<Response<List<User>>> GetUsers();
    Task<Response<User>> GetUserById(int id);
}
