using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SIPSale.Application.Dtos.BookingAddOns;
using SIPSale.Domain.Interfaces;

namespace SIPSale.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BookingAddOnsController : BaseController
{
    
    public BookingAddOnsController(IMapper mapper, IUnitOfWork unitOfWork) : base(mapper, unitOfWork)
    {
    }

    // Add methods for handling booking add-ons here
    // For example:
    
    [HttpGet("")]
    public async Task<IActionResult> GetAllBookingAddOns()
    {
        try
        {
            var bookingAddOns = await _unitOfWork.BookingAddOns.GetAll();
            return Ok(bookingAddOns);
        }
        catch (Exception e)
        {
            return StatusCode(500, $"Internal server error: {e.Message}");
        }
    }
    
    [HttpGet("{id}")]
    public async Task<IActionResult> GetBookingAddOnById(int id)
    {
        try
        {
            var bookingAddOn = await _unitOfWork.BookingAddOns.GetById(id);
            if (bookingAddOn == null)
                return NotFound("Booking add-on not found");
            
            return Ok(bookingAddOn);
        }
        catch (Exception e)
        {
            return StatusCode(500, $"Internal server error: {e.Message}");
        }
    }
    
    [HttpPost("")]
    public async Task<IActionResult> CreateBookingAddOn([FromBody] BookingAddOnDto bookingAddOnRequest)
    {
        if (!ModelState.IsValid)
            return BadRequest("Invalid data provided");
        
        try
        {
            // Map the BookingAddOn entity
            var createdBookingAddOn = _mapper.Map<Domain.Entities.BookingAddOn>(bookingAddOnRequest);
            await _unitOfWork.BookingAddOns.Add(createdBookingAddOn);
            
            await _unitOfWork.CompleteAsync();
            
            return CreatedAtAction(nameof(GetBookingAddOnById), new { id = createdBookingAddOn.Id }, createdBookingAddOn);
        }
        catch (Exception e)
        {
            return StatusCode(500, $"Internal server error: {e.Message}");
        }
    }
    
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateBookingAddOn(int id, [FromBody] BookingAddOnDto updateBookingAddOnRequest)
    {
        if (!ModelState.IsValid)
            return BadRequest("Invalid data provided");
        
        try
        {
            var existingBookingAddOn = await _unitOfWork.BookingAddOns.GetById(id);
            if (existingBookingAddOn == null)
                return NotFound("Booking add-on not found");
            
            // Map the updated properties
            _mapper.Map(updateBookingAddOnRequest, existingBookingAddOn);
            
            await _unitOfWork.CompleteAsync();
            
            return Ok(existingBookingAddOn);
        }
        catch (Exception e)
        {
            return StatusCode(500, $"Internal server error: {e.Message}");
        }
    }
    
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteBookingAddOn(int id)
    {
        try
        {
            var existingBookingAddOn = await _unitOfWork.BookingAddOns.GetById(id);
            if (existingBookingAddOn == null)
                return NotFound("Booking add-on not found");
            
            await _unitOfWork.BookingAddOns.Delete(existingBookingAddOn);
            await _unitOfWork.CompleteAsync();
            
            return NoContent(); // 204 No Content
        }
        catch (Exception e)
        {
            return StatusCode(500, $"Internal server error: {e.Message}");
        }
    }
    
    
    
}