using System.Net;
using Microsoft.EntityFrameworkCore;
using AutoMapper;
using Domain.Entities;
using Application.Interfaces;
using WebApi.Responses;
using Infrastructure.Data;

namespace Application.Services;

public class PaymentService(IMapper mapper, ApplicationDbContext dbContext) : IPaymentService
{
    private readonly IMapper _mapper = mapper;
    private readonly ApplicationDbContext _dbContext = dbContext;

    public async Task<Response<string>> Add(AddPaymentDto paymentDto)
    {
        var payment = _mapper.Map<Payment>(paymentDto);
        await _dbContext.Payments.AddAsync(payment);
        await _dbContext.SaveChangesAsync();
        return new Response<string>(HttpStatusCode.OK, "Payment added successfully!");
    }

    public async Task<Response<string>> Update(int paymentId, UpdatePaymentDto paymentDto)
    {
        var payment = await _dbContext.Payments.FindAsync(paymentId);
        if (payment == null)
            return new Response<string>(HttpStatusCode.NotFound, "Payment not found!");

        _mapper.Map(paymentDto, payment);
        await _dbContext.SaveChangesAsync();
        return new Response<string>(HttpStatusCode.OK, "Payment updated successfully!");
    }

    public async Task<Response<string>> Delete(int paymentId)
    {
        var payment = await _dbContext.Payments.FindAsync(paymentId);
        if (payment == null)
            return new Response<string>(HttpStatusCode.NotFound, "Payment not found!");

        _dbContext.Payments.Remove(payment);
        await _dbContext.SaveChangesAsync();
        return new Response<string>(HttpStatusCode.OK, "Payment deleted successfully!");
    }

    public async Task<Response<List<Payment>>> GetPayments()
    {
        var payments = await _dbContext.Payments.ToListAsync();
        return new Response<List<Payment>>(HttpStatusCode.OK, "Payments retrieved", payments);
    }

    public async Task<Response<Payment>> GetPaymentById(int paymentId)
    {
        var payment = await _dbContext.Payments.FirstOrDefaultAsync(p => p.Id == paymentId);
        if (payment == null)
            return new Response<Payment>(HttpStatusCode.NotFound, "Payment not found!");

        return new Response<Payment>(HttpStatusCode.OK, "Payment retrieved", payment);
    }
}
