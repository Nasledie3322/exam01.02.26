using AutoMapper;
using Domain.Entities;
using Application.DTOs;

namespace Application.MappingProfiles;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<AddUserDto, User>();
        CreateMap<UpdateUserDto, User>();
        CreateMap<User, UserDto>();

        CreateMap<AddCourseDto, Course>();
        CreateMap<UpdateCourseDto, Course>();
        CreateMap<Course, CourseDto>();

        CreateMap<AddPlanDto, Plan>();
        CreateMap<UpdatePlanDto, Plan>();
        CreateMap<Plan, PlanDto>();

        CreateMap<AddPaymentDto, Payment>();
        CreateMap<UpdatePaymentDto, Payment>();
        CreateMap<Payment, PaymentDto>();

        CreateMap<AddSubscriptionDto, Subscription>();
        CreateMap<UpdateSubscriptionDto, Subscription>();
        CreateMap<Subscription, SubscriptionDto>();

        CreateMap<AddCourseAccessDto, CourseAccess>();
        CreateMap<UpdateCourseAccessDto, CourseAccess>();
        CreateMap<CourseAccess, CourseAccessDto>();
    }
}
