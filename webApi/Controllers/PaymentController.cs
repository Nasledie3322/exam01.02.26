using Microsoft.AspNetCore.Mvc;
using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using WebApi.Responses;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PaymentsController : ControllerBase
{
    private readonly IPaymentService _paymentService;

    public PaymentsController(IPaymentService paymentService)
    {
        _paymentService = paymentService;
    }

    [HttpGet]
    public async Task<Response<List<Payment>>> GetPayments()
    {
        return await _paymentService.GetPayments();
    }

    [HttpGet("{id}")]
    public async Task<Response<Payment>> GetPaymentById(int id)
    {
        return await _paymentService.GetPaymentById(id);
    }

    [HttpPost]
    public async Task<Response<string>> AddPayment(AddPaymentDto dto)
    {
        return await _paymentService.Add(dto);
    }

    [HttpPut("{id}")]
    public async Task<Response<string>> UpdatePayment(int id, UpdatePaymentDto dto)
    {
        return await _paymentService.Update(id, dto);
    }

    [HttpDelete("{id}")]
    public async Task<Response<string>> DeletePayment(int id)
    {
        return await _paymentService.Delete(id);
    }
}
