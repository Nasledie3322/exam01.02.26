using Domain.Entities;
using WebApi.Responses;

namespace Application.Interfaces;
public interface IPaymentService
{
    Task<Response<string>> Add(AddPaymentDto paymentDto);
    Task<Response<string>> Update(int paymentId, UpdatePaymentDto paymentDto);
    Task<Response<string>> Delete(int paymentId);
    Task<Response<List<Payment>>> GetPayments();
    Task<Response<Payment>> GetPaymentById(int paymentId);
}
