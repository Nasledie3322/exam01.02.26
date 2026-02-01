using Domain.Entities;
using WebApi.Responses;

namespace Application.Interfaces;

public interface ICourseAccessService
{
    Task<Response<string>> Add(AddCourseAccessDto courseAccessDto);
    Task<Response<string>> Update(int courseAccessId, UpdateCourseAccessDto courseAccessDto);
    Task<Response<string>> Delete(int courseAccessId);
    Task<Response<List<CourseAccess>>> GetCourseAccesses();
    Task<Response<CourseAccess>> GetCourseAccessById(int courseAccessId);
}
