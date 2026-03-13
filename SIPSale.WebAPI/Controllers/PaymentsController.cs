using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SIPSale.Application.Dtos.Payments;
using SIPSale.Domain.Interfaces;

namespace SIPSale.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PaymentsController : BaseController
{
    
    public PaymentsController(IMapper mapper, IUnitOfWork unitOfWork) : base(mapper, unitOfWork)
    {
    }

    // Add methods for handling payment-related requests here
    // For example:
    
    [HttpGet("")]
    public async Task<IActionResult> GetAllPayments()
    {
        try
        {
            var payments = await _unitOfWork.Payments.GetAll();
            return Ok(payments);
        }
        catch (Exception e)
        {
            return StatusCode(500, $"Internal server error: {e.Message}");
        }
    }
    
    // Additional methods for creating, updating, and deleting payments can be added here
    [HttpGet("{id}")]
    public async Task<IActionResult> GetPaymentById(int id)
    {
        try
        {
            var payment = await _unitOfWork.Payments.GetById(id);
            if (payment == null)
                return NotFound("Payment not found");
            
            return Ok(payment);
        }
        catch (Exception e)
        {
            return StatusCode(500, $"Internal server error: {e.Message}");
        }
    }
    
    [HttpPost("")]
    public async Task<IActionResult> CreatePayment([FromBody] PaymentDto paymentRequest)
    {
        if (!ModelState.IsValid)
            return BadRequest("Invalid data provided");
        
        try
        {
            // Map the Payment entity
            var paymentData = _mapper.Map<Domain.Entities.Payment>(paymentRequest);
            await _unitOfWork.Payments.Add(paymentData);
            
            await _unitOfWork.CompleteAsync();
            
            return CreatedAtAction(nameof(GetPaymentById), new { id = paymentData.Id }, paymentData);
        }
        catch (Exception e)
        {
            return StatusCode(500, $"Internal server error: {e.Message}");
        }
    }
    
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdatePayment(int id, [FromBody] PaymentDto updatePaymentRequest)
    {
        if (!ModelState.IsValid)
            return BadRequest("Invalid data provided");
        
        try
        {
            var existingPayment = await _unitOfWork.Payments.GetById(id);
            if (existingPayment == null)
                return NotFound("Payment not found");
            
            // Map the updated properties
            _mapper.Map(updatePaymentRequest, existingPayment);
            
            await _unitOfWork.CompleteAsync();
            
            return Ok(existingPayment);
        }
        catch (Exception e)
        {
            return StatusCode(500, $"Internal server error: {e.Message}");
        }
    }
    
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePayment(int id)
    {
        try
        {
            var existingPayment = await _unitOfWork.Payments.GetById(id);
            if (existingPayment == null)
                return NotFound("Payment not found");
            
            await _unitOfWork.Payments.Delete(existingPayment);
            await _unitOfWork.CompleteAsync();
            
            return NoContent(); // 204 No Content
        }
        catch (Exception e)
        {
            return StatusCode(500, $"Internal server error: {e.Message}");
        }
    }
    
}